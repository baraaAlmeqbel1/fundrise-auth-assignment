using FundRise.Core.DTOs;

namespace FundRise.Core.Interfaces
{
    public interface ICampaignFollowerService
    {
        Task<(bool Success, string? Error, bool IsFollowing)> FollowAsync(int userId, int campaignId);
        Task<(bool Success, string? Error, bool IsFollowing)> UnfollowAsync(int userId, int campaignId);
        Task<List<CampaignDto>> GetFollowedCampaignsAsync(int userId);
    }
}
