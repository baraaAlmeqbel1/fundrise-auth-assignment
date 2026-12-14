
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FundRise.Core.DTOs;

public class CreateCampaignDto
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

    [Required]
    [Range(0.01, double.MaxValue,
        ErrorMessage = "Funding goal must be greater than zero.")]
    public decimal Goal { get; set; }

    [Required]
    [Range(7, 60,
        ErrorMessage = "Duration must be between 7 and 60 days.")]
    public int DurationDays { get; set; }

    // Optional image URL for backward compatibility.
    [MaxLength(500)]
    public string? CoverImageUrl { get; set; }

    // Upload an image directly from the computer.
    public IFormFile? CoverImage { get; set; }
}
