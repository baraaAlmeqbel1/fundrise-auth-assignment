using FundRise.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/owner/dashboard")]
    [Authorize(Roles = "CampaignOwner")]
    public class OwnerDashboardController : ControllerBase
    {
        private readonly IOwnerDashboardService _dashboardService;

        public OwnerDashboardController(IOwnerDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOwnerDashboard()
        {
            var ownerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(ownerIdClaim, out var ownerId))
                return Unauthorized(new { message = "Invalid user identifier." });

            var result = await _dashboardService.GetOwnerDashboardAsync(ownerId);
            return Ok(result);
        }
    }
}