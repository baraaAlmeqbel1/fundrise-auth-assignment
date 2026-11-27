using FundRise.Core.DTOs;

namespace FundRise.Core.Interfaces;

public interface ICampaignReviewService
{
    Task<CampaignReviewDto> SubmitAsync(int campaignId, int ownerId);

    Task<List<CampaignReviewDto>> GetPendingAsync();

    Task<CampaignReviewDto> ApproveAsync(int campaignId);

    Task<CampaignReviewDto> RejectAsync(int campaignId, string reason);
}