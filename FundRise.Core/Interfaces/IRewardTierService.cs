using FundRise.Core.DTOs;

namespace FundRise.Core.Interfaces;

public interface IRewardTierService
{
    Task<List<RewardTierDto>> GetByCampaignAsync(int campaignId);

    Task<RewardTierDto> CreateAsync(int campaignId, int ownerId, CreateRewardTierDto dto);

    Task<RewardTierDto> UpdateAsync(int campaignId, int tierId, int ownerId, UpdateRewardTierDto dto);

    Task DeleteAsync(int campaignId, int tierId, int ownerId);
}