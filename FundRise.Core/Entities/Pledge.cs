using FundRise.Core.Enums;

namespace FundRise.Core.Entities
{
    public class Pledge
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public int BackerId { get; set; }
        public int? RewardTierId { get; set; }

        public decimal Amount { get; set; }
        public PledgeStatus Status { get; set; } = PledgeStatus.Pending;

        public string? GatewayReference { get; set; }
        public string? CaptureId { get; set; }
        public string? RefundReference { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }
        public DateTime? RefundedAt { get; set; }

        public Campaign Campaign { get; set; } = null!;
        public User Backer { get; set; } = null!;
        public RewardTier? RewardTier { get; set; }
    }
}