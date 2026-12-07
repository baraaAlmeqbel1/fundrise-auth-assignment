namespace FundRise.Core.DTOs;

public class MyPledgeDto
{
    public int Id { get; set; }

    public int CampaignId { get; set; }
    public string CampaignTitle { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public int? RewardTierId { get; set; }
    public string? RewardTitle { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}