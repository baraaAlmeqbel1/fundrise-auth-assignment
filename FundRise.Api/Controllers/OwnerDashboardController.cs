
using FundRise.Core.Services;
using FundRise.Core.DTOs;
using FundRise.Infra.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/owner/dashboard")]
    [Authorize(Roles = "CampaignOwner")]
    public class OwnerDashboardController : ControllerBase
    {
        private readonly IOwnerDashboardService _dashboardService;
        private readonly AppDbContext _context;

        public OwnerDashboardController(
            IOwnerDashboardService dashboardService,
            AppDbContext context)
        {
            _dashboardService = dashboardService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetOwnerDashboard()
        {
            var ownerIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(ownerIdClaim, out var ownerId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user identifier."
                });
            }

            var result =
                await _dashboardService.GetOwnerDashboardAsync(ownerId);

            return Ok(result);
        }

        [HttpGet("/api/owner/campaigns")]
        public async Task<IActionResult> GetMyCampaigns()
        {
            var ownerIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(ownerIdClaim, out var ownerId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user identifier."
                });
            }

            var campaigns = await _context.Campaigns
                .AsNoTracking()
                .Include(c => c.Category)
                .Where(c => c.OwnerId == ownerId)
                .OrderByDescending(c => c.CreatedAt)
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

            return Ok(new
            {
                campaigns
            });
        }
    }
}
