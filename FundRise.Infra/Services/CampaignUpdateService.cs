
using FundRise.Core.DTOs;
using FundRise.Core.Entities;
using FundRise.Core.Enums;
using FundRise.Core.Exceptions;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services;

public class CampaignUpdateService : ICampaignUpdateService
{
    private readonly AppDbContext _context;
    private readonly INotificationService _notificationService;

    public CampaignUpdateService(
        AppDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<List<CampaignUpdateDto>> GetByCampaignAsync(int campaignId)
    {
        var exists = await _context.Campaigns
            .AnyAsync(c => c.Id == campaignId);

        if (!exists)
            throw new NotFoundException("Campaign not found.");

        return await _context.CampaignUpdates
            .AsNoTracking()
            .Where(u => u.CampaignId == campaignId)
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new CampaignUpdateDto
            {
                Id = u.Id,
                Title = u.Title,
                Text = u.Text,
                ImageUrl = u.ImageUrl,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CampaignUpdateDto> CreateAsync(
        int campaignId,
        int ownerId,
        CreateCampaignUpdateDto dto)
    {
        var campaign = await _context.Campaigns
            .FirstOrDefaultAsync(c => c.Id == campaignId)
            ?? throw new NotFoundException("Campaign not found.");

        if (campaign.OwnerId != ownerId)
            throw new ForbiddenException(
                "You can only post updates to your own campaigns.");

        if (campaign.Status == CampaignStatus.Draft ||
            campaign.Status == CampaignStatus.PendingReview ||
            campaign.Status == CampaignStatus.Rejected)
        {
            throw new BadRequestException(
                $"Cannot post updates while campaign status is {campaign.Status}.");
        }

        var now = DateTime.UtcNow;

        var update = new CampaignUpdate
        {
            CampaignId = campaignId,
            Title = dto.Title.Trim(),
            Text = dto.Text.Trim(),
            ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl)
                ? null
                : dto.ImageUrl.Trim(),
            CreatedAt = now
        };

        _context.CampaignUpdates.Add(update);

        var followerIds = await _context.CampaignFollowers
            .Where(f => f.CampaignId == campaignId)
            .Select(f => f.UserId)
            .ToListAsync();

        var backerIds = await _context.Pledges
            .Where(p => p.CampaignId == campaignId)
            .Select(p => p.BackerId)
            .ToListAsync();

        var recipientIds = followerIds
            .Concat(backerIds)
            .Where(id => id != ownerId)
            .Distinct()
            .ToList();

        // Save the campaign update first.
        await _context.SaveChangesAsync();

        // Send in-app notifications and emails through the shared service.
        if (recipientIds.Count > 0)
        {
            await _notificationService.NotifyManyAsync(
                recipientIds,
                $"Update: {campaign.Title}",
                update.Title,
                $"/campaigns/{campaign.Id}");
        }

        return new CampaignUpdateDto
        {
            Id = update.Id,
            Title = update.Title,
            Text = update.Text,
            ImageUrl = update.ImageUrl,
            CreatedAt = update.CreatedAt
        };
    }
}