using System.ComponentModel.DataAnnotations;

namespace FundRise.Core.DTOs
{
    public class CampaignDetailsDto
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Story { get; set; } = string.Empty;
        public string CoverImageUrl { get; set; } = string.Empty;
        public decimal Goal { get; set; }
        public decimal RaisedAmount { get; set; }
        public int BackersCount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? EndDate { get; set; }
        public int DaysLeft { get; set; }
        public double PercentFunded { get; set; }
        public List<RewardTierDto> RewardTiers { get; set; } = new();
        public List<CampaignUpdateDto> Updates { get; set; } = new();
    }

    public class CampaignUpdateDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class CreateCampaignUpdateDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Text { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }

    public class NotificationDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Link { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}