using FundRise.Core.DTOs;
using FundRise.Core.Entities;
using FundRise.Core.Enums;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services
{
    public class PledgeService : IPledgeService
    {
        private readonly AppDbContext _context;
        private readonly IPayPalService _payPal;

        public PledgeService(AppDbContext context, IPayPalService payPal)
        {
            _context = context;
            _payPal = payPal;
        }

        public async Task<CreatePledgeResponseDto> CreatePledgeAsync(
            int campaignId, int backerId, CreatePledgeDto dto)
        {
            if (dto.Amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");

            var backer = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == backerId && u.IsActive);

            if (backer == null)
                throw new KeyNotFoundException("Backer was not found or is inactive.");

            if (backer.RoleId != 3)
                throw new UnauthorizedAccessException("Only backers can create pledges.");

            var campaign = await _context.Campaigns
                .FirstOrDefaultAsync(c => c.Id == campaignId);

            if (campaign == null)
                throw new KeyNotFoundException("Campaign was not found.");

            if (campaign.Status != CampaignStatus.Live)
                throw new InvalidOperationException("Campaign is not Live.");

            if (campaign.OwnerId == backerId)
                throw new InvalidOperationException(
                    "Campaign owners cannot pledge to their own campaigns.");

            int? tierId = null;

            await using (var transaction =
                await _context.Database.BeginTransactionAsync())
            {
                if (dto.RewardTierId.HasValue)
                {
                    var tier = await _context.RewardTiers
                        .FirstOrDefaultAsync(t =>
                            t.Id == dto.RewardTierId.Value &&
                            t.CampaignId == campaignId);

                    if (tier == null)
                        throw new ArgumentException(
                            "Reward tier does not belong to this campaign.");

                    if (dto.Amount < tier.MinAmount)
                        throw new ArgumentException(
                            "Pledge amount must meet the reward tier minimum.");

                    int changed;

                    if (tier.Limit.HasValue)
                    {
                        changed = await _context.RewardTiers
                            .Where(t => t.Id == tier.Id &&
                                        t.ClaimedCount < t.Limit)
                            .ExecuteUpdateAsync(setters =>
                                setters.SetProperty(
                                    t => t.ClaimedCount,
                                    t => t.ClaimedCount + 1));

                        if (changed == 0)
                            throw new InvalidOperationException(
                                "This reward tier is full.");
                    }
                    else
                    {
                        changed = await _context.RewardTiers
                            .Where(t => t.Id == tier.Id)
                            .ExecuteUpdateAsync(setters =>
                                setters.SetProperty(
                                    t => t.ClaimedCount,
                                    t => t.ClaimedCount + 1));

                        if (changed == 0)
                            throw new KeyNotFoundException(
                                "Reward tier was not found.");
                    }

                    tierId = tier.Id;
                }

                var pledge = new Pledge
                {
                    CampaignId = campaignId,
                    BackerId = backerId,
                    RewardTierId = tierId,
                    Amount = dto.Amount,
                    Status = PledgeStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Pledges.Add(pledge);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                try
                {
                    var order = await _payPal.CreateOrderAsync(
                        pledge.Amount, pledge.Id);

                    pledge.GatewayReference = order.OrderId;
                    await _context.SaveChangesAsync();

                    return new CreatePledgeResponseDto
                    {
                        PledgeId = pledge.Id,
                        Status = "Pending",
                        ApprovalUrl = order.ApprovalUrl
                    };
                }
                catch
                {
                    await ReleaseFailedPledgeAsync(pledge.Id);
                    throw;
                }
            }
        }

        private async Task ReleaseFailedPledgeAsync(int pledgeId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var pledge = await _context.Pledges
                .FirstOrDefaultAsync(p => p.Id == pledgeId);

            if (pledge == null || pledge.Status != PledgeStatus.Pending)
                return;

            pledge.Status = PledgeStatus.Failed;

            if (pledge.RewardTierId.HasValue)
            {
                await _context.RewardTiers
                    .Where(t => t.Id == pledge.RewardTierId.Value &&
                                t.ClaimedCount > 0)
                    .ExecuteUpdateAsync(setters =>
                        setters.SetProperty(
                            t => t.ClaimedCount,
                            t => t.ClaimedCount - 1));
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
    }
}