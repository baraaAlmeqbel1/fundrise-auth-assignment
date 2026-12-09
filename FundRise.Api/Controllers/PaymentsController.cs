using System.Security.Claims;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/payments")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("{orderId}/capture")]
        public async Task<IActionResult> Capture(string orderId)
        {
            var value =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                User.FindFirstValue("sub") ??
                User.FindFirstValue("id");

            if (!int.TryParse(value, out var backerId))
                return Unauthorized(new { message = "Invalid user ID." });

            try
            {
                var status = await _paymentService.CaptureAsync(
                    orderId, backerId);

                return Ok(new
                {
                    orderId,
                    status,
                    message = status == "Paid"
                        ? "Payment confirmed successfully."
                        : "PayPal has not confirmed a completed payment yet."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
        [HttpPost("campaigns/{campaignId}/refund")]
        public async Task<IActionResult> RefundCampaign(int campaignId)
        {
            var count = await _paymentService.RefundCampaignPledgesAsync(campaignId);
            return Ok(new { campaignId, refundedCount = count });
        }
    }
}