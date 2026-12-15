namespace FundRise.Core.DTOs.OwnerDashboard
{
    public class TierPledgesDto
    {
        public int RewardTierId { get; set; }
        public string RewardTitle { get; set; } = string.Empty;
        public int PledgesCount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}