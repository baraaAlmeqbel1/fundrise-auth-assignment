using FundRise.Core.Entities;
using FundRise.Core.DTOs;
using FundRise.Core.Enums;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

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
            string coverImageUrl)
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
                CoverImageUrl = coverImageUrl?.Trim(),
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

            if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
            {
                var term = queryParams.SearchTerm.Trim().ToLower();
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
                "most_funded" => query.OrderByDescending(c => c.RaisedAmount),
                "ending_soon" => query.OrderBy(c => c.EndDate),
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
       
    }
}