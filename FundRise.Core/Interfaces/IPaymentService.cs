namespace FundRise.Core.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CaptureAsync(string orderId, int backerId);
        Task<int> RefundCampaignPledgesAsync(int campaignId);
    }
}