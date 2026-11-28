using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers;

[ApiController]
[Route("api/campaigns/{campaignId:int}/tiers")]
[Authorize(Roles = "CampaignOwner")]
public class RewardTiersController : ControllerBase
{
    private readonly IRewardTierService _rewardTierService;

    public RewardTiersController(IRewardTierService rewardTierService)
    {
        _rewardTierService = rewardTierService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<RewardTierDto>>> GetAll(int campaignId)
    {
        var tiers = await _rewardTierService.GetByCampaignAsync(campaignId);
        return Ok(tiers);
    }

    [HttpPost]
    public async Task<ActionResult<RewardTierDto>> Create(int campaignId, [FromBody] CreateRewardTierDto dto)
    {
        var tier = await _rewardTierService.CreateAsync(campaignId, GetUserId(), dto);
        return CreatedAtAction(nameof(GetAll), new { campaignId }, tier);
    }

    [HttpPut("{tierId:int}")]
    public async Task<ActionResult<RewardTierDto>> Update(int campaignId, int tierId, [FromBody] UpdateRewardTierDto dto)
    {
        var tier = await _rewardTierService.UpdateAsync(campaignId, tierId, GetUserId(), dto);
        return Ok(tier);
    }

    [HttpDelete("{tierId:int}")]
    public async Task<IActionResult> Delete(int campaignId, int tierId)
    {
        await _rewardTierService.DeleteAsync(campaignId, tierId, GetUserId());
        return NoContent();
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}