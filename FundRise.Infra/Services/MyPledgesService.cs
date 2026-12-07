using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;
using FundRise.Core.Enums;
using FundRise.Core.Exceptions;
using FundRise.Core.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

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

    public async Task<byte[]> GetReceiptAsync(int pledgeId, int userId)
    {
        var pledge = await _context.Pledges
            .AsNoTracking()
            .Include(p => p.Campaign)
            .Include(p => p.RewardTier)
            .Include(p => p.Backer)
            .FirstOrDefaultAsync(p => p.Id == pledgeId)
            ?? throw new NotFoundException("Pledge not found.");

        if (pledge.BackerId != userId)
            throw new ForbiddenException("You can only download receipts for your own pledges.");

        if (pledge.Status != PledgeStatus.Paid)
            throw new BadRequestException("A receipt is only available for paid pledges.");

        return BuildReceiptPdf(pledge);
    }
    private static byte[] BuildReceiptPdf(Pledge pledge)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Text("FundRise - Pledge Receipt")
                    .FontSize(22).Bold().FontColor(Colors.Blue.Darken2);

                page.Content().PaddingVertical(20).Column(column =>
                {
                    column.Spacing(8);

                    column.Item().Text($"Receipt number: {pledge.Id}");
                    column.Item().Text($"Backer: {pledge.Backer.FullName}");
                    column.Item().Text($"Campaign: {pledge.Campaign.Title}");
                    column.Item().Text($"Amount: {pledge.Amount:F2} USD");
                    column.Item().Text($"Reward: {pledge.RewardTier?.Title ?? "No reward"}");
                    column.Item().Text($"Paid at (UTC): {pledge.PaidAt:yyyy-MM-dd HH:mm}");
                    column.Item().Text($"PayPal capture ID: {pledge.CaptureId}");
                });

                page.Footer()
                    .AlignCenter()
                    .Text("Thank you for supporting this campaign.");
            });
        }).GeneratePdf();
    }
}