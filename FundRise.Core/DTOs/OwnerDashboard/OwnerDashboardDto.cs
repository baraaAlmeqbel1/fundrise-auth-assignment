namespace FundRise.Core.DTOs.OwnerDashboard
{
    public class OwnerDashboardDto
    {
        public List<OwnerDashboardCampaignDto> Campaigns { get; set; } = new();

        public List<DailyRaisedDto> DailyRaised { get; set; } = new();

        public List<TierPledgesDto> TierPledges { get; set; } = new();
    }
}