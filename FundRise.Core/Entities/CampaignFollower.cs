namespace FundRise.Core.Entities
{
    public class CampaignFollower
    {
        public int CampaignId { get; set; }
        public int UserId { get; set; }
        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;

        public Campaign Campaign { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}