using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers;

[ApiController]
[Route("api/admin/campaigns")]
[Authorize(Roles = "Admin")]
public class CampaignReviewController : ControllerBase
{
    private readonly ICampaignReviewService _reviewService;

    public CampaignReviewController(ICampaignReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost("{campaignId:int}/cancel")]
    public async Task<IActionResult> Cancel(int campaignId, [FromBody] CancelCampaignDto dto)
    {
        var claimValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub") ??
            User.FindFirstValue("id");

        if (!int.TryParse(claimValue, out var adminUserId))
            return Unauthorized(new { message = "Valid admin user ID was not found in the token." });

        await _reviewService.CancelAsync(campaignId, adminUserId, dto);

        return Ok(new
        {
            campaignId,
            status = "Cancelled",
            message = "Campaign cancelled and paid pledges refund process triggered."
        });
    }
}