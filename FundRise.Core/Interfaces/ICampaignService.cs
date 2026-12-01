using FundRise.Core.DTOs;
using FundRise.Core.Entities;

namespace FundRise.Core.Interfaces
{
    public interface ICampaignService
    {
        Task<PagedResultDto<CampaignDto>> GetPublicCampaignsAsync(CampaignQueryParamsDto queryParams);
        Task<(bool Success, string? Error, Campaign? Data)> CreateAsync(
            int ownerId, string title, string summary, string story,
            int categoryId, decimal goal, int durationDays, string coverImageUrl);

        Task<PagedResultDto<CampaignDto>> GetPublicCampaignsAsync(CampaignQueryParamsDto queryParams); 

        
        Task<CampaignDetailsDto?> GetCampaignDetailsAsync(int campaignId);
    }
}