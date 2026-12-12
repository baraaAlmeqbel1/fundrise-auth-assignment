using FundRise.Core.Enums;

namespace FundRise.Core.Entities
{
    public class Campaign
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public int CategoryId { get; set; }

        public string Title { get; set; } = null!;
        public string Summary { get; set; } = null!;
        public string Story { get; set; } = null!;
        public string? CoverImageUrl { get; set; }

        public decimal Goal { get; set; }
        public decimal RaisedAmount { get; set; }
        public int BackersCount { get; set; }

        public CampaignStatus Status { get; set; } = CampaignStatus.Draft;
        public int DurationDays { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? SubmittedAt { get; set; }
        public DateTime? LaunchedAt { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string? DecisionReason { get; set; }

        public User Owner { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<RewardTier> RewardTiers { get; set; } = new List<RewardTier>();
        public ICollection<Pledge> Pledges { get; set; } = new List<Pledge>();
        public ICollection<CampaignUpdate> Updates { get; set; } = new List<CampaignUpdate>();
        public ICollection<CampaignFollower> Followers { get; set; } = new List<CampaignFollower>();
        public string? CancellationReason { get; set; }
        public DateTime? CancelledAt { get; set; }
        public int? CancelledByAdminId { get; set; }
    }
}