namespace FundRise.Core.Entities
{
    public class RewardTier
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal MinAmount { get; set; }
        public int? Limit { get; set; }
        public int ClaimedCount { get; set; }

        public Campaign Campaign { get; set; } = null!;
        public ICollection<Pledge> Pledges { get; set; } = new List<Pledge>();
    }
}