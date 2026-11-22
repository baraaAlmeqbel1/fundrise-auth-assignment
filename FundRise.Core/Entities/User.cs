namespace FundRise.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? PhotoUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? OwnerSince { get; set; }

        public Role Role { get; set; } = null!;
        public ICollection<Campaign> OwnedCampaigns { get; set; } = new List<Campaign>();
        public ICollection<Pledge> Pledges { get; set; } = new List<Pledge>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<CampaignFollower> FollowedCampaigns { get; set; } = new List<CampaignFollower>();
    }
}