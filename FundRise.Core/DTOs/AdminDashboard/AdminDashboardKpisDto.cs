
namespace FundRise.Core.DTOs.AdminDashboard
{
    public class AdminDashboardKpisDto
    {
        public int LiveCampaignsCount { get; set; }

        public decimal RaisedThisMonth { get; set; }

        public decimal SuccessRate { get; set; }

        public int BackersThisMonth { get; set; }
    }
}