using System.ComponentModel.DataAnnotations;

namespace FundRise.Core.DTOs
{
    public class CancelCampaignDto
    {
        [Required(ErrorMessage = "Cancellation reason is required.")]
        [StringLength(1000, MinimumLength = 5)]
        public string Reason { get; set; } = string.Empty;
    }
}