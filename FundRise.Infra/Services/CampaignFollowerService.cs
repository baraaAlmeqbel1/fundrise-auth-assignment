using FundRise.Core.DTOs;
using FundRise.Core.Entities;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services
{
    public class CampaignFollowerService : ICampaignFollowerService
    {
        private readonly AppDbContext _context;

        public CampaignFollowerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string? Error, bool IsFollowing)> FollowAsync(int userId, int campaignId)
        {
            var campaignExists = await _context.Campaigns
                .AnyAsync(c => c.Id == campaignId);

            if (!campaignExists)
            {
                return (false, "Campaign not found.", false);
            }

            var existingFollow = await _context.CampaignFollowers
                .FirstOrDefaultAsync(f => f.CampaignId == campaignId && f.UserId == userId);

           
            if (existingFollow != null)
            {
                return (false, "You are already following this campaign.", true);
            }

            var follower = new CampaignFollower
            {
                CampaignId = campaignId,
                UserId = userId,
                FollowedAt = DateTime.UtcNow
            };

            _context.CampaignFollowers.Add(follower);
            await _context.SaveChangesAsync();

            return (true, null, true);
        }

        public async Task<(bool Success, string? Error, bool IsFollowing)> UnfollowAsync(int userId, int campaignId)
        {
            var existingFollow = await _context.CampaignFollowers
                .FirstOrDefaultAsync(f => f.CampaignId == campaignId && f.UserId == userId);

            if (existingFollow == null)
            {
                return (false, "You are not following this campaign.", false);
            }

            _context.CampaignFollowers.Remove(existingFollow);
            await _context.SaveChangesAsync();

            return (true, null, false);
        }

        public async Task<List<CampaignDto>> GetFollowedCampaignsAsync(int userId)
        {
            return await _context.CampaignFollowers
                .AsNoTracking()
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.FollowedAt)
                .Select(f => new CampaignDto
                {
                    Id = f.Campaign.Id,
                    OwnerId = f.Campaign.OwnerId,
                    CategoryId = f.Campaign.CategoryId,
                    Title = f.Campaign.Title,
                    Summary = f.Campaign.Summary,
                    Story = f.Campaign.Story,
                    Goal = f.Campaign.Goal,
                    RaisedAmount = f.Campaign.RaisedAmount,
                    BackersCount = f.Campaign.BackersCount,
                    DurationDays = f.Campaign.DurationDays,
                    CoverImageUrl = f.Campaign.CoverImageUrl ?? string.Empty,
                    Status = f.Campaign.Status.ToString()
                })
                .ToListAsync();
        }
    }
}