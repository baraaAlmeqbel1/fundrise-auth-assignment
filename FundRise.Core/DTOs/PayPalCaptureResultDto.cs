namespace FundRise.Core.DTOs
{
    public class PayPalCaptureResultDto
    {
        public string Status { get; set; } = null!;
        public string? CaptureId { get; set; }
    }
}