
namespace FundRise.Core.DTOs
{
    public class CampaignDto
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Story { get; set; } = string.Empty;
        public decimal Goal { get; set; }
        public decimal RaisedAmount { get; set; }
        public int BackersCount { get; set; }
        public int DurationDays { get; set; }
        public string ? CoverImageUrl { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
