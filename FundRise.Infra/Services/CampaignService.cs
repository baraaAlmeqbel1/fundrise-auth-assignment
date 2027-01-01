using FundRise.Core.Entities;
using FundRise.Core.DTOs;
using FundRise.Core.Enums;
using FundRise.Core.Services;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FundRise.Infra.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly AppDbContext _context;

        public CampaignService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string? Error, Campaign? Data)> CreateAsync(
            int ownerId,
            string title,
            string summary,
            string story,
            int categoryId,
            decimal goal,
            int durationDays,
            string? coverImageUrl)
        {
            if (durationDays < 7 || durationDays > 60)
            {
                return (false, "Duration must be between 7 and 60 days.", null);
            }

            if (goal <= 0)
            {
                return (false, "Funding goal must be greater than zero.", null);
            }

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == categoryId);

            if (!categoryExists)
            {
                return (false, "Selected category does not exist.", null);
            }

            var campaign = new Campaign
            {
                OwnerId = ownerId,
                CategoryId = categoryId,
                Title = title.Trim(),
                Summary = summary.Trim(),
                Story = story.Trim(),
                Goal = goal,
                RaisedAmount = 0m,
                BackersCount = 0,
                DurationDays = durationDays,
                CoverImageUrl = string.IsNullOrWhiteSpace(coverImageUrl)
            ? null
            : coverImageUrl.Trim(),
                Status = CampaignStatus.Draft
            };

            _context.Campaigns.Add(campaign);
            await _context.SaveChangesAsync();

            return (true, null, campaign);
        }

        public async Task<PagedResultDto<CampaignDto>> GetPublicCampaignsAsync(CampaignQueryParamsDto queryParams)
        {
            var query = _context.Campaigns
                .AsNoTracking()
                .Include(c => c.Category)
                .Where(c => c.Status == CampaignStatus.Live ||
                            c.Status == CampaignStatus.Successful ||
                            c.Status == CampaignStatus.Failed)
                .AsQueryable();

            var searchText = queryParams.SearchTerm;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var term = searchText.Trim().ToLower();
                query = query.Where(c => c.Title.ToLower().Contains(term) ||
                                         c.Summary.ToLower().Contains(term));
            }
            

            if (queryParams.CategoryId.HasValue && queryParams.CategoryId > 0)
            {
                query = query.Where(c => c.CategoryId == queryParams.CategoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryParams.Status))
            {
                if (Enum.TryParse<CampaignStatus>(queryParams.Status, true, out var status))
                {
                    query = query.Where(c => c.Status == status);
                }
            }

            if (queryParams.EndingSoon)
            {
                var now = DateTime.UtcNow;
                var in48Hours = now.AddHours(48);
                query = query.Where(c => c.Status == CampaignStatus.Live &&
                                         c.EndDate >= now &&
                                         c.EndDate <= in48Hours);
            }

            query = queryParams.SortBy?.ToLower() switch
            {
                "most_funded" or "mostfunded" => query.OrderByDescending(c => c.RaisedAmount),
                "ending_soon" or "endingsoon" => query
                    .OrderBy(c => c.EndDate == null)
                    .ThenBy(c => c.EndDate),
                _ => query.OrderByDescending(c => c.CreatedAt)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .Select(c => new CampaignDto
                {
                    Id = c.Id,
                    OwnerId = c.OwnerId,
                    CategoryId = c.CategoryId,
                    CategoryName = c.Category.Name,
                    Title = c.Title,
                    Summary = c.Summary,
                    Story = c.Story,
                    Goal = c.Goal,
                    RaisedAmount = c.RaisedAmount,
                    BackersCount = c.BackersCount,
                    DurationDays = c.DurationDays,
                    CoverImageUrl = c.CoverImageUrl ?? string.Empty,
                    Status = c.Status.ToString(),
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return new PagedResultDto<CampaignDto>
            {
                TotalCount = totalCount,
                PageNumber = queryParams.PageNumber,
                PageSize = queryParams.PageSize,
                Items = items
            };
        }

        public async Task<(bool Success, string? Error, Campaign? Data)> UpdateAsync(
            int campaignId,
            int ownerId,
            string title,
            string summary,
            string story,
            int categoryId,
            decimal goal,
            int durationDays,
            string? coverImageUrl)
        {
            var campaign = await _context.Campaigns
                .FirstOrDefaultAsync(c => c.Id == campaignId);

            if (campaign is null)
                return (false, "Campaign not found.", null);

            if (campaign.OwnerId != ownerId)
                return (false, "You can only edit your own campaigns.", null);

            if (campaign.Status != CampaignStatus.Draft &&
                campaign.Status != CampaignStatus.Rejected)
            {
                return (
                    false,
                    $"Only Draft or Rejected campaigns can be edited. Current status: {campaign.Status}.",
                    null);
            }

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(summary) ||
                string.IsNullOrWhiteSpace(story))
            {
                return (false, "Title, summary, and story are required.", null);
            }

            if (title.Trim().Length > 150)
                return (false, "Title cannot exceed 150 characters.", null);

            if (summary.Trim().Length > 300)
                return (false, "Summary cannot exceed 300 characters.", null);

            if (goal <= 0)
                return (false, "Funding goal must be greater than zero.", null);

            if (durationDays < 7 || durationDays > 60)
                return (false, "Duration must be between 7 and 60 days.", null);

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == categoryId);

            if (!categoryExists)
                return (false, "Selected category does not exist.", null);

            campaign.Title = title.Trim();
            campaign.Summary = summary.Trim();
            campaign.Story = story.Trim();
            campaign.CategoryId = categoryId;
            campaign.Goal = goal;
            campaign.DurationDays = durationDays;

            // Keep the current image unless a new URL or uploaded image is provided.
            if (!string.IsNullOrWhiteSpace(coverImageUrl))
                campaign.CoverImageUrl = coverImageUrl.Trim();

            // Do not reset RaisedAmount, BackersCount, or existing reward tiers.
            await _context.SaveChangesAsync();

            return (true, null, campaign);
        }
        public async Task<CampaignDetailsDto?> GetCampaignDetailsAsync(int campaignId)
        {
            var campaign = await _context.Campaigns
                .AsNoTracking()
                .Include(c => c.Category)
                .Include(c => c.Owner)
                .Include(c => c.RewardTiers)
                .Include(c => c.Updates)
                .FirstOrDefaultAsync(c => c.Id == campaignId);

            if (campaign == null) return null;

            var daysLeft = campaign.EndDate.HasValue
                ? (int)Math.Max((campaign.EndDate.Value - DateTime.UtcNow).TotalDays, 0)
                : 0;

            var percentFunded = campaign.Goal > 0
                ? (double)(campaign.RaisedAmount / campaign.Goal) * 100
                : 0;

            return new CampaignDetailsDto
            {
                Id = campaign.Id,
                OwnerId = campaign.OwnerId,
                OwnerName = campaign.Owner.FullName,
                CategoryId = campaign.CategoryId,
                CategoryName = campaign.Category.Name,
                Title = campaign.Title,
                Summary = campaign.Summary,
                Story = campaign.Story,
                CoverImageUrl = campaign.CoverImageUrl ?? string.Empty,
                Goal = campaign.Goal,
                RaisedAmount = campaign.RaisedAmount,
                BackersCount = campaign.BackersCount,
                Status = campaign.Status.ToString(),
                EndDate = campaign.EndDate,
                DaysLeft = daysLeft,
                PercentFunded = Math.Round(percentFunded, 2),
                RewardTiers = campaign.RewardTiers.Select(t => new RewardTierDto
                {
                    Id = t.Id,
                    CampaignId = t.CampaignId,
                    Title = t.Title,
                    Description = t.Description,
                    MinAmount = t.MinAmount,
                    Limit = t.Limit,
                    ClaimedCount = t.ClaimedCount,
                    RemainingCount = t.Limit.HasValue ? Math.Max(t.Limit.Value - t.ClaimedCount, 0) : null
                }).ToList(),
                Updates = campaign.Updates.OrderByDescending(u => u.CreatedAt).Select(u => new CampaignUpdateDto
                {
                    Id = u.Id,
                    Title = u.Title,
                    Text = u.Text,
                    ImageUrl = u.ImageUrl,
                    CreatedAt = u.CreatedAt
                }).ToList()
            };
        }
    }
}