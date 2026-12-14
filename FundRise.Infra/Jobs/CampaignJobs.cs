using FundRise.Core.Enums;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FundRise.Infra.Jobs
{
    public class CampaignJobs
    {
        private readonly AppDbContext _context;
        private readonly IPaymentService _paymentService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<CampaignJobs> _logger;

        public CampaignJobs(
            AppDbContext context,
            IPaymentService paymentService,
            INotificationService notificationService,
            ILogger<CampaignJobs> logger)
        {
            _context = context;
            _paymentService = paymentService;
            _logger = logger;
            _notificationService = notificationService;
        }

        public async Task CloseEndedCampaignsAsync()
        {
            _logger.LogInformation("Starting CloseEndedCampaigns job...");

            var now = DateTime.UtcNow;

            var expiredCampaigns = await _context.Campaigns
                .Where(c => c.Status == CampaignStatus.Live && c.EndDate <= now)
                .ToListAsync();

            foreach (var campaign in expiredCampaigns)
            {
                if (campaign.RaisedAmount >= campaign.Goal)
                {
                    campaign.Status = CampaignStatus.Successful;
                }
                else
                {
                    campaign.Status = CampaignStatus.Failed;
                }

                campaign.ClosedAt = now;
                _logger.LogInformation($"Campaign {campaign.Id} closed as {campaign.Status}");
            }

            await _context.SaveChangesAsync();

            foreach (var campaign in expiredCampaigns)
            {
                var backerIds = await _context.Pledges
                    .Where(p => p.CampaignId == campaign.Id && p.Status == PledgeStatus.Paid)
                    .Select(p => p.BackerId)
                    .ToListAsync();

                var title = $"Campaign {campaign.Status}";
                var result = campaign.Status == CampaignStatus.Successful
                    ? "reached its goal"
                    : "did not reach its goal";

                await _notificationService.NotifyAsync(
                    campaign.OwnerId,
                    title,
                    $"Your campaign \"{campaign.Title}\" {result}.",
                    $"/campaigns/{campaign.Id}");

                await _notificationService.NotifyManyAsync(
                    backerIds,
                    title,
                    $"The campaign \"{campaign.Title}\" you backed {result}.",
                    $"/campaigns/{campaign.Id}");
            }

            var failedCampaigns = expiredCampaigns
                .Where(c => c.Status == CampaignStatus.Failed)
                .Select(c => c.Id)
                .ToList();

            if (failedCampaigns.Any())
            {
                foreach (var campaignId in failedCampaigns)
                {
                    _logger.LogInformation($"Triggering refund for failed campaign {campaignId}");

                    try
                    {
                        var refundedCount = await _paymentService.RefundCampaignPledgesAsync(campaignId);
                        _logger.LogInformation(
                            $"Completed refunds for campaign {campaignId}. Refunded pledges count: {refundedCount}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error while refunding pledges for campaign {campaignId}");
                    }
                }
            }
        }

        public async Task NotifyCampaignsEndingSoonAsync()
        {
            var now = DateTime.UtcNow;
            var in48Hours = now.AddHours(48);

            var endingSoon = await _context.Campaigns
                .Where(c => c.Status == CampaignStatus.Live &&
                            c.EndDate > now &&
                            c.EndDate <= in48Hours)
                .ToListAsync();

            foreach (var campaign in endingSoon)
            {
                var link = $"/campaigns/{campaign.Id}";

                // Do not send the same reminder twice for the same campaign.
                var alreadySent = await _context.Notifications
                    .AnyAsync(n => n.Title == "Campaign ending soon" && n.Link == link);

                if (alreadySent)
                    continue;

                var followerIds = await _context.CampaignFollowers
                    .Where(f => f.CampaignId == campaign.Id)
                    .Select(f => f.UserId)
                    .ToListAsync();

                await _notificationService.NotifyManyAsync(
                    followerIds,
                    "Campaign ending soon",
                    $"The campaign \"{campaign.Title}\" you follow ends in less than 48 hours.",
                    link);
            }
        }
    }
}