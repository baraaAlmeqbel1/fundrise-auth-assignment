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
            var campaignIds = await _context.Campaigns
                .Where(c => c.OwnerId == ownerId)
                .Select(c => c.Id)
                .ToListAsync();

            var thirtyDaysAgo = DateTime.UtcNow.Date.AddDays(-30);

            var paidPledges = await _context.Pledges
                .AsNoTracking()
                .Where(p => campaignIds.Contains(p.CampaignId)
                    && p.Status == PledgeStatus.Paid
                    && p.PaidAt != null
                    && p.PaidAt >= thirtyDaysAgo)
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

            var tierPledges = await _context.Pledges
                .AsNoTracking()
                .Where(p => campaignIds.Contains(p.CampaignId)
                    && p.RewardTierId != null)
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
                DailyRaised = dailyRaised,
                TierPledges = tierPledges
            };
        }
    }
}