namespace FundRise.Core.DTOs;

public class RewardTierDto
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MinAmount { get; set; }
    public int? Limit { get; set; }
    public int ClaimedCount { get; set; }
    public int? RemainingCount { get; set; }
}