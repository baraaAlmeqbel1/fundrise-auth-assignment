namespace FundRise.Core.DTOs;

public class CampaignReviewDto
{
    public int Id { get; set; }
    public int OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public decimal Goal { get; set; }
    public int DurationDays { get; set; }
    public int RewardTiersCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? SubmittedAt { get; set; }
    public DateTime? LaunchedAt { get; set; }
    public DateTime? EndDate { get; set; }
    public string? DecisionReason { get; set; }
}