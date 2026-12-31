
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FundRise.Core.DTOs;

public class UpdateCampaignDto
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    public string Story { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    [Range(0.01, double.MaxValue,
        ErrorMessage = "Funding goal must be greater than zero.")]
    public decimal Goal { get; set; }

    [Range(7, 60,
        ErrorMessage = "Duration must be between 7 and 60 days.")]
    public int DurationDays { get; set; }

    [MaxLength(500)]
    public string? CoverImageUrl { get; set; }

    // Optional: if omitted, keep the existing image.
    public IFormFile? CoverImage { get; set; }
}