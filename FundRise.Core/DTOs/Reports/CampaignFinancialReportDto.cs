namespace FundRise.Core.DTOs.Reports
{
    public class CampaignFinancialReportDto
    {
        public int CampaignId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Goal { get; set; }
        public decimal RaisedAmount { get; set; }
        public int PledgesCount { get; set; }
        public decimal RefundedAmount { get; set; }
        public string FinalStatus { get; set; } = string.Empty;
        public DateTime? ClosedAt { get; set; }
    }
}