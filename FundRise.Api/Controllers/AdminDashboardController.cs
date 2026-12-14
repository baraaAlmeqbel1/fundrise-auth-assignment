
using FundRise.Core.DTOs.AdminDashboard;
using FundRise.Core.Entities;
using FundRise.Core.Enums;
using FundRise.Infra.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/admin/dashboard")]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminDashboardController(AppDbContext context)
        {
            _context = context;
        }

        // FR-25: Dashboard KPI cards
        [HttpGet("kpis")]
        public async Task<ActionResult<AdminDashboardKpisDto>> GetKpis()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var nextMonthStart = monthStart.AddMonths(1);
            var ninetyDaysAgo = now.AddDays(-90);

            var liveCampaignsCount = await _context.Campaigns
                .CountAsync(c => c.Status == CampaignStatus.Live);

            var raisedThisMonth = await _context.Pledges
                .Where(p => p.Status == PledgeStatus.Paid
                    && p.PaidAt != null
                    && p.PaidAt >= monthStart
                    && p.PaidAt < nextMonthStart)
                .SumAsync(p => (decimal?)p.Amount) ?? 0m;

            var closedCampaigns = await _context.Campaigns
                .Where(c =>
                    (c.Status == CampaignStatus.Successful ||
                     c.Status == CampaignStatus.Failed) &&
                    c.ClosedAt != null &&
                    c.ClosedAt >= ninetyDaysAgo &&
                    c.ClosedAt <= now)
                .Select(c => c.Status)
                .ToListAsync();

            var successfulCount = closedCampaigns
                .Count(s => s == CampaignStatus.Successful);

            var unsuccessfulCount = closedCampaigns.Count;

            var successRate = unsuccessfulCount == 0
                ? 0m
                : Math.Round(
                    successfulCount * 100m / unsuccessfulCount,
                    2);

            var backersThisMonth = await _context.Pledges
                .Where(p => p.Status == PledgeStatus.Paid
                    && p.PaidAt != null
                    && p.PaidAt >= monthStart
                    && p.PaidAt < nextMonthStart)
                .Select(p => p.BackerId)
                .Distinct()
                .CountAsync();

            return Ok(new AdminDashboardKpisDto
            {
                LiveCampaignsCount = liveCampaignsCount,
                RaisedThisMonth = raisedThisMonth,
                SuccessRate = successRate,
                BackersThisMonth = backersThisMonth
            });
        }

        // FR-26: Amount raised per month for the last 6 months
        [HttpGet("charts/monthly-raised")]
        public async Task<ActionResult<List<MonthlyRaisedDto>>> GetMonthlyRaised()
        {
            var now = DateTime.UtcNow;
            var currentMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var firstMonth = currentMonth.AddMonths(-5);
            var nextMonth = currentMonth.AddMonths(1);

            var paidPledges = await _context.Pledges
                .AsNoTracking()
                .Where(p => p.Status == PledgeStatus.Paid
                    && p.PaidAt != null
                    && p.PaidAt >= firstMonth
                    && p.PaidAt < nextMonth)
                .Select(p => new
                {
                    p.PaidAt,
                    p.Amount
                })
                .ToListAsync();

            var monthlyTotals = paidPledges
                .GroupBy(p => new
                {
                    Year = p.PaidAt!.Value.Year,
                    Month = p.PaidAt.Value.Month
                })
                .ToDictionary(
                    g => (g.Key.Year, g.Key.Month),
                    g => g.Sum(p => p.Amount));

            var result = new List<MonthlyRaisedDto>();

            for (var monthDate = firstMonth;
                 monthDate < nextMonth;
                 monthDate = monthDate.AddMonths(1))
            {
                monthlyTotals.TryGetValue(
                    (monthDate.Year, monthDate.Month),
                    out var amount);

                result.Add(new MonthlyRaisedDto
                {
                    Year = monthDate.Year,
                    Month = monthDate.Month,
                    Amount = amount
                });
            }

            return Ok(result);
        }

        // FR-26: 10 live campaigns closest to their end date
        [HttpGet("charts/top-ending-campaigns")]
        public async Task<ActionResult<List<EndingCampaignFundingDto>>> GetTopEndingCampaigns()
        {
            var now = DateTime.UtcNow;

            var campaigns = await _context.Campaigns
                .AsNoTracking()
                .Where(c => c.Status == CampaignStatus.Live
                    && c.EndDate != null
                    && c.EndDate >= now)
                .OrderBy(c => c.EndDate)
                .Take(10)
                .Select(c => new EndingCampaignFundingDto
                {
                    CampaignId = c.Id,
                    Title = c.Title,
                    Goal = c.Goal,
                    RaisedAmount = c.RaisedAmount,
                    PercentageFunded = c.Goal <= 0
                        ? 0m
                        : Math.Round(c.RaisedAmount * 100m / c.Goal, 2),
                    EndDate = c.EndDate
                })
                .ToListAsync();

            return Ok(campaigns);
        }
    }
}