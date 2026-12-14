using FundRise.Core.DTOs;

namespace FundRise.Core.Services
{
    public interface IPayPalService
    {
        Task<(string OrderId, string ApprovalUrl)> CreateOrderAsync(
            decimal amount, int pledgeId);

        Task<PayPalCaptureResultDto> CaptureOrderAsync(string orderId);

        Task<string> RefundCaptureAsync(string captureId, int pledgeId);

    }

}