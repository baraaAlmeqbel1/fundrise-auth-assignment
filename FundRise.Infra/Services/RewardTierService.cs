using FundRise.Core.DTOs;
using FundRise.Core.Entities;
using FundRise.Core.Enums;
using FundRise.Core.Exceptions;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services;

public class RewardTierService : IRewardTierService
{
    private const int MaxTiersPerCampaign = 5;
    private readonly AppDbContext _context;

    public RewardTierService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<List<RewardTierDto>> GetByCampaignAsync(int campaignId)
    {
        var campaignExists = await _context.Campaigns.AnyAsync(c => c.Id == campaignId);
        if (!campaignExists)
            throw new NotFoundException("Campaign not found.");

        var tiers = await _context.RewardTiers
            .AsNoTracking()
            .Where(t => t.CampaignId == campaignId)
            .OrderBy(t => t.MinAmount)
            .ToListAsync();

        return tiers.Select(ToDto).ToList();
    }

    public async Task<RewardTierDto> CreateAsync(int campaignId, int ownerId, CreateRewardTierDto dto)
    {
        await GetEditableCampaignAsync(campaignId, ownerId);

        var tiersCount = await _context.RewardTiers.CountAsync(t => t.CampaignId == campaignId);
        if (tiersCount >= MaxTiersPerCampaign)
            throw new BadRequestException($"A campaign can have at most {MaxTiersPerCampaign} reward tiers.");

        var tier = new RewardTier
        {
            CampaignId = campaignId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            MinAmount = dto.MinAmount,
            Limit = dto.Limit,
            ClaimedCount = 0
        };

        _context.RewardTiers.Add(tier);
        await _context.SaveChangesAsync();

        return ToDto(tier);
    }

    public async Task<RewardTierDto> UpdateAsync(int campaignId, int tierId, int ownerId, UpdateRewardTierDto dto)
    {
        await GetEditableCampaignAsync(campaignId, ownerId);
        var tier = await GetTierAsync(campaignId, tierId);

        tier.Title = dto.Title.Trim();
        tier.Description = dto.Description.Trim();
        tier.MinAmount = dto.MinAmount;
        tier.Limit = dto.Limit;

        await _context.SaveChangesAsync();

        return ToDto(tier);
    }

    public async Task DeleteAsync(int campaignId, int tierId, int ownerId)
    {
        await GetEditableCampaignAsync(campaignId, ownerId);
        var tier = await GetTierAsync(campaignId, tierId);

        _context.RewardTiers.Remove(tier);
        await _context.SaveChangesAsync();
    }

    private async Task<Campaign> GetEditableCampaignAsync(int campaignId, int ownerId)
    {
        var campaign = await _context.Campaigns
            .FirstOrDefaultAsync(c => c.Id == campaignId)
            ?? throw new NotFoundException("Campaign not found.");

        if (campaign.OwnerId != ownerId)
            throw new ForbiddenException("You can only manage reward tiers of your own campaigns.");

        if (campaign.Status != CampaignStatus.Draft && campaign.Status != CampaignStatus.Rejected)
            throw new BadRequestException("Reward tiers can only be changed while the campaign is Draft or Rejected.");

        return campaign;
    }

    private async Task<RewardTier> GetTierAsync(int campaignId, int tierId)
    {
        return await _context.RewardTiers
            .FirstOrDefaultAsync(t => t.Id == tierId && t.CampaignId == campaignId)
            ?? throw new NotFoundException("Reward tier not found.");
    }

    private static RewardTierDto ToDto(RewardTier tier)
    {
        return new RewardTierDto
        {
            Id = tier.Id,
            CampaignId = tier.CampaignId,
            Title = tier.Title,
            Description = tier.Description,
            MinAmount = tier.MinAmount,
            Limit = tier.Limit,
            ClaimedCount = tier.ClaimedCount,
            RemainingCount = tier.Limit.HasValue
                ? Math.Max(tier.Limit.Value - tier.ClaimedCount, 0)
                : null
        };
    }
}