using System.ComponentModel.DataAnnotations;

namespace FundRise.Core.DTOs
{
    public class CreatePledgeDto
    {
        [Required]
        [Range(0.01, 9999999999999999.99)]
        public decimal Amount { get; set; }

        public int? RewardTierId { get; set; }
    }
}