using FundRise.Core.Enums;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;
        private readonly IPayPalService _payPal;
        private readonly INotificationService _notificationService;

        public PaymentService(AppDbContext context, IPayPalService payPal, INotificationService notificationService)
        {
            _context = context;
            _payPal = payPal;
            _notificationService = notificationService;
        }

        public async Task<string> CaptureAsync(string orderId, int backerId)
        {
            var pledge = await _context.Pledges
                .Include(p => p.Campaign)
                .FirstOrDefaultAsync(p => p.GatewayReference == orderId);

            if (pledge == null)
                throw new KeyNotFoundException("Pledge was not found.");

            if (pledge.BackerId != backerId)
                throw new UnauthorizedAccessException(
                    "You cannot capture another user's pledge.");

            if (pledge.Status == PledgeStatus.Paid)
                return "Paid";

            if (pledge.Status != PledgeStatus.Pending)
                return pledge.Status.ToString();

            if (pledge.Campaign.Status != CampaignStatus.Live)
                throw new InvalidOperationException(
                    "Campaign is no longer Live.");

            // PayPal confirms the capture; do not mark Paid before this call.
            var result = await _payPal.CaptureOrderAsync(orderId);

            if (result.Status != "COMPLETED" ||
                string.IsNullOrWhiteSpace(result.CaptureId))
            {
                // Keep Pending when PayPal has not confirmed completion.
                return result.Status;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            // Reload and lock in the current state through a conditional update.
            var changed = await _context.Pledges
                .Where(p => p.Id == pledge.Id &&
                            p.Status == PledgeStatus.Pending)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.Status, PledgeStatus.Paid)
                    .SetProperty(p => p.CaptureId, result.CaptureId)
                    .SetProperty(p => p.PaidAt, DateTime.UtcNow));

            if (changed == 0)
            {
                await transaction.RollbackAsync();

                var currentStatus = await _context.Pledges
                    .Where(p => p.Id == pledge.Id)
                    .Select(p => p.Status)
                    .FirstAsync();

                return currentStatus.ToString();
            }

            await _context.Campaigns
                .Where(c => c.Id == pledge.CampaignId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.RaisedAmount,
                        c => c.RaisedAmount + pledge.Amount)
                    .SetProperty(c => c.BackersCount,
                        c => c.BackersCount + 1));

            await transaction.CommitAsync();

            await _notificationService.NotifyAsync(
            pledge.Campaign.OwnerId,
            "New pledge",
             $"You received a new pledge of {pledge.Amount:F2} USD on \"{pledge.Campaign.Title}\".",
             $"/campaigns/{pledge.CampaignId}");

            return "Paid";
        }
        public async Task<int> RefundCampaignPledgesAsync(int campaignId)
        {
            var campaign = await _context.Campaigns
                .FirstOrDefaultAsync(c => c.Id == campaignId);

            if (campaign == null)
                throw new KeyNotFoundException("Campaign was not found.");

            if (campaign.Status != CampaignStatus.Failed &&
                campaign.Status != CampaignStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "Refunds are only allowed for Failed or Cancelled campaigns.");
            }

            var paidPledges = await _context.Pledges
                .Where(p => p.CampaignId == campaignId &&
                            p.Status == PledgeStatus.Paid)
                .ToListAsync();

            var refundedCount = 0;

            foreach (var pledge in paidPledges)
            {
                if (string.IsNullOrWhiteSpace(pledge.CaptureId))
                    continue;

                var refundId = await _payPal.RefundCaptureAsync(
                    pledge.CaptureId, pledge.Id);

                pledge.Status = PledgeStatus.Refunded;
                pledge.RefundReference = refundId;
                pledge.RefundedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                await _notificationService.NotifyAsync(
                pledge.BackerId,
                 "Refund made",
                 $"Your pledge of {pledge.Amount:F2} USD to \"{campaign.Title}\" was refunded.",
                 $"/campaigns/{campaignId}");

                refundedCount++;
            }

            return refundedCount;
        }
    }
}