using FundRise.Core.DTOs.OwnerDashboard;
using FundRise.Core.Enums;
using FundRise.Core.Services;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services
{
    public class OwnerDashboardService : IOwnerDashboardService
    {
        private readonly AppDbContext _context;

        public OwnerDashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OwnerDashboardDto> GetOwnerDashboardAsync(int ownerId)
        {
            // Get all campaigns owned by the logged-in user.
            var campaigns = await _context.Campaigns
                .AsNoTracking()
                .Where(c => c.OwnerId == ownerId)
                .Include(c => c.Category)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var campaignIds = campaigns
                .Select(c => c.Id)
                .ToList();

            // Map campaigns, including the category name.
            var campaignDtos = campaigns
                .Select(c => new OwnerDashboardCampaignDto
                {
                    Id = c.Id,
                    OwnerId = c.OwnerId,

                    CategoryId = c.CategoryId,
                    CategoryName = c.Category != null
                        ? c.Category.Name
                        : string.Empty,

                    Title = c.Title,
                    Summary = c.Summary,
                    Story = c.Story,
                    CoverImageUrl = c.CoverImageUrl,

                    Goal = c.Goal,
                    RaisedAmount = c.RaisedAmount,
                    BackersCount = c.BackersCount,

                    DurationDays = c.DurationDays,
                    Status = c.Status.ToString(),
                    CreatedAt = c.CreatedAt,
                    EndDate = c.EndDate,
                    RejectionReason = c.DecisionReason
                })
                .ToList();

            // Calculate daily amounts from paid pledges over the last 30 days.
            var thirtyDaysAgo = DateTime.UtcNow.Date.AddDays(-30);

            var paidPledges = await _context.Pledges
                .AsNoTracking()
                .Where(p =>
                    campaignIds.Contains(p.CampaignId) &&
                    p.Status == PledgeStatus.Paid &&
                    p.PaidAt != null &&
                    p.PaidAt >= thirtyDaysAgo)
                .Select(p => new
                {
                    p.PaidAt,
                    p.Amount
                })
                .ToListAsync();

            var dailyRaised = paidPledges
                .GroupBy(p => p.PaidAt!.Value.Date)
                .Select(g => new DailyRaisedDto
                {
                    Date = g.Key,
                    Amount = g.Sum(p => p.Amount)
                })
                .OrderBy(d => d.Date)
                .ToList();

            // Aggregate pledges associated with reward tiers.
            var tierPledges = await _context.Pledges
                .AsNoTracking()
                .Where(p =>
                    campaignIds.Contains(p.CampaignId) &&
                    p.RewardTierId != null)
                .GroupBy(p => new
                {
                    p.RewardTierId,
                    RewardTitle = p.RewardTier!.Title
                })
                .Select(g => new TierPledgesDto
                {
                    RewardTierId = g.Key.RewardTierId!.Value,
                    RewardTitle = g.Key.RewardTitle,
                    PledgesCount = g.Count(),
                    TotalAmount = g.Sum(p => p.Amount)
                })
                .ToListAsync();

            return new OwnerDashboardDto
            {
                Campaigns = campaignDtos,
                DailyRaised = dailyRaised,
                TierPledges = tierPledges
            };
        }
    }
}