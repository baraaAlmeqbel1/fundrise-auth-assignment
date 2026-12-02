using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers;

[ApiController]
[Route("api/campaigns/{campaignId:int}/updates")]
public class CampaignUpdatesController : ControllerBase
{
    private readonly ICampaignUpdateService _updateService;

    public CampaignUpdatesController(ICampaignUpdateService updateService)
    {
        _updateService = updateService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<CampaignUpdateDto>>> GetUpdates(int campaignId)
    {
        var updates = await _updateService.GetByCampaignAsync(campaignId);
        return Ok(updates);
    }

    [HttpPost]
    [Authorize(Roles = "CampaignOwner")]
    public async Task<ActionResult<CampaignUpdateDto>> CreateUpdate(
        int campaignId,
        [FromBody] CreateCampaignUpdateDto dto)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!int.TryParse(userIdClaim, out var ownerId))
            return Unauthorized(new { message = "Invalid user identifier." });

        var created = await _updateService.CreateAsync(campaignId, ownerId, dto);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}