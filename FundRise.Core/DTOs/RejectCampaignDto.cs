using System.ComponentModel.DataAnnotations;

namespace FundRise.Core.DTOs;

public class RejectCampaignDto
{
    [Required(ErrorMessage = "A reason is required when rejecting a campaign.")]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}