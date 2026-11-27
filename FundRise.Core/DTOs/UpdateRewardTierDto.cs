using System.ComponentModel.DataAnnotations;

namespace FundRise.Core.DTOs;

public class UpdateRewardTierDto
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "Minimum amount must be greater than zero.")]
    public decimal MinAmount { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Limit must be at least 1, or empty for unlimited.")]
    public int? Limit { get; set; }
}