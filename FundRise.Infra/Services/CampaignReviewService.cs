using FundRise.Core.DTOs;
using FundRise.Core.Entities;
using FundRise.Core.Enums;
using FundRise.Core.Exceptions;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services;

public class CampaignReviewService : ICampaignReviewService
{
    private readonly AppDbContext _context;
    private readonly IPaymentService _paymentService;
    private readonly INotificationService _notificationService; 
    public CampaignReviewService(AppDbContext context, IPaymentService paymentService, INotificationService notificationService)
    {
        _context = context;
        _paymentService = paymentService;
        _notificationService = notificationService;
    }

    public async Task<CampaignReviewDto> SubmitAsync(int campaignId, int ownerId)
    {
        var campaign = await GetCampaignAsync(campaignId);

        if (campaign.OwnerId != ownerId)
            throw new ForbiddenException("You can only submit your own campaigns.");

        if (campaign.Status != CampaignStatus.Draft && campaign.Status != CampaignStatus.Rejected)
            throw new BadRequestException(
                $"Only Draft or Rejected campaigns can be submitted. Current status: {campaign.Status}.");

        if (!campaign.RewardTiers.Any())
            throw new BadRequestException(
                "A campaign needs at least one reward tier before it can be submitted.");

        campaign.Status = CampaignStatus.PendingReview;
        campaign.SubmittedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return ToDto(campaign);
    }

    public async Task<List<CampaignReviewDto>> GetPendingAsync()
    {
        var campaigns = await _context.Campaigns
            .AsNoTracking()
            .Include(c => c.Owner)
            .Include(c => c.RewardTiers)
            .Where(c => c.Status == CampaignStatus.PendingReview)
            .OrderBy(c => c.SubmittedAt)
            .ToListAsync();

        return campaigns.Select(ToDto).ToList();
    }

    public async Task<CampaignReviewDto> ApproveAsync(int campaignId)
    {
        var campaign = await GetCampaignAsync(campaignId);
        EnsurePendingReview(campaign, "approved");

        var now = DateTime.UtcNow;
        campaign.Status = CampaignStatus.Live;
        campaign.LaunchedAt = now;
        campaign.EndDate = now.AddDays(campaign.DurationDays);
        campaign.DecisionReason = null;

        await _context.SaveChangesAsync();

        await _notificationService.NotifyAsync(
         campaign.OwnerId,
         "Campaign approved",
          $"Your campaign \"{campaign.Title}\" is now Live.",
          $"/campaigns/{campaign.Id}");

        return ToDto(campaign);
    }

    public async Task<CampaignReviewDto> RejectAsync(int campaignId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new BadRequestException("A reason is required when rejecting a campaign.");

        var campaign = await GetCampaignAsync(campaignId);
        EnsurePendingReview(campaign, "rejected");

        campaign.Status = CampaignStatus.Rejected;
        campaign.DecisionReason = reason.Trim();

        await _context.SaveChangesAsync();

        await _notificationService.NotifyAsync(
        campaign.OwnerId,
        "Campaign rejected",
        $"Your campaign \"{campaign.Title}\" was rejected. Reason: {campaign.DecisionReason}",
        $"/campaigns/{campaign.Id}");
        return ToDto(campaign);
    }

    public async Task CancelAsync(int campaignId, int adminUserId, CancelCampaignDto dto)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.Reason))
            throw new BadRequestException("A reason is required when cancelling a campaign.");

        var campaign = await GetCampaignAsync(campaignId);

        if (campaign.Status != CampaignStatus.Live)
            throw new BadRequestException(
                $"Only Live campaigns can be cancelled. Current status: {campaign.Status}.");

        var trimmedReason = dto.Reason.Trim();
        campaign.Status = CampaignStatus.Cancelled;
        campaign.CancellationReason = trimmedReason;
        campaign.DecisionReason = trimmedReason;
        campaign.CancelledAt = DateTime.UtcNow;
        campaign.CancelledByAdminId = adminUserId;

        await _context.SaveChangesAsync();

        await _paymentService.RefundCampaignPledgesAsync(campaignId);
    }

    private async Task<Campaign> GetCampaignAsync(int campaignId)
    {
        return await _context.Campaigns
            .Include(c => c.Owner)
            .Include(c => c.RewardTiers)
            .FirstOrDefaultAsync(c => c.Id == campaignId)
            ?? throw new NotFoundException("Campaign not found.");
    }

    private static void EnsurePendingReview(Campaign campaign, string action)
    {
        if (campaign.Status != CampaignStatus.PendingReview)
            throw new BadRequestException(
                $"Only campaigns pending review can be {action}. Current status: {campaign.Status}.");
    }

    private static CampaignReviewDto ToDto(Campaign campaign)
    {
        return new CampaignReviewDto
        {
            Id = campaign.Id,
            OwnerId = campaign.OwnerId,
            OwnerName = campaign.Owner.FullName,
            Title = campaign.Title,
            Summary = campaign.Summary,
            Goal = campaign.Goal,
            DurationDays = campaign.DurationDays,
            RewardTiersCount = campaign.RewardTiers.Count,
            Status = campaign.Status.ToString(),
            SubmittedAt = campaign.SubmittedAt,
            LaunchedAt = campaign.LaunchedAt,
            EndDate = campaign.EndDate,
            DecisionReason = campaign.DecisionReason
        };
    }
}