using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers;

[ApiController]
[Route("api")]
public class CampaignReviewController : ControllerBase
{
    private readonly ICampaignReviewService _reviewService;

    public CampaignReviewController(ICampaignReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost("campaigns/{campaignId:int}/submit")]
    [Authorize(Roles = "CampaignOwner")]
    public async Task<ActionResult<CampaignReviewDto>> Submit(int campaignId)
    {
        var result = await _reviewService.SubmitAsync(campaignId, GetUserId());
        return Ok(result);
    }

    [HttpGet("admin/campaigns/pending")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<CampaignReviewDto>>> GetPending()
    {
        var result = await _reviewService.GetPendingAsync();
        return Ok(result);
    }

    [HttpPost("admin/campaigns/{campaignId:int}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CampaignReviewDto>> Approve(int campaignId)
    {
        var result = await _reviewService.ApproveAsync(campaignId);
        return Ok(result);
    }

    [HttpPost("admin/campaigns/{campaignId:int}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CampaignReviewDto>> Reject(int campaignId, [FromBody] RejectCampaignDto dto)
    {
        var result = await _reviewService.RejectAsync(campaignId, dto.Reason);
        return Ok(result);
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}