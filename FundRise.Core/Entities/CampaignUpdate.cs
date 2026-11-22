namespace FundRise.Core.Entities
{
    public class CampaignUpdate
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public string Title { get; set; } = null!;
        public string Text { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Campaign Campaign { get; set; } = null!;
    }
}