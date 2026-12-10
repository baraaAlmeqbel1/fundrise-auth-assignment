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
        private readonly ILogger<CampaignJobs> _logger;

        public CampaignJobs(
            AppDbContext context,
            IPaymentService paymentService,
            ILogger<CampaignJobs> logger)
        {
            _context = context;
            _paymentService = paymentService;
            _logger = logger;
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
    }
}