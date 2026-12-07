using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services;

public class MyPledgesService : IMyPledgesService
{
    private readonly AppDbContext _context;

    public MyPledgesService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MyPledgeDto>> GetMyPledgesAsync(int backerId)
    {
        return await _context.Pledges
            .AsNoTracking()
            .Where(p => p.BackerId == backerId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new MyPledgeDto
            {
                Id = p.Id,
                CampaignId = p.CampaignId,
                CampaignTitle = p.Campaign.Title,
                Amount = p.Amount,
                RewardTierId = p.RewardTierId,
                RewardTitle = p.RewardTier != null ? p.RewardTier.Title : null,
                Status = p.Status.ToString(),
                CreatedAt = p.CreatedAt,
                PaidAt = p.PaidAt
            })
            .ToListAsync();
    }
}