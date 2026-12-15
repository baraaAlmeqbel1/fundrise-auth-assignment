
namespace FundRise.Core.DTOs.AdminDashboard
{
    public class EndingCampaignFundingDto
    {
        public int CampaignId { get; set; }

        public string Title { get; set; } = string.Empty;

        public decimal Goal { get; set; }

        public decimal RaisedAmount { get; set; }

        public decimal PercentageFunded { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
