using FundRise.Core.Entities;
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
    }
}
