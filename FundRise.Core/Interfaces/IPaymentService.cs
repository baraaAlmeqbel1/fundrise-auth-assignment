namespace FundRise.Core.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CaptureAsync(string orderId, int backerId);
    }
}