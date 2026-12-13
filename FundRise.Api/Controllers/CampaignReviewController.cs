using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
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
        return Ok(await _reviewService.GetPendingAsync());
    }

    [HttpPost("admin/campaigns/{campaignId:int}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CampaignReviewDto>> Approve(int campaignId)
    {
        return Ok(await _reviewService.ApproveAsync(campaignId));
    }

    [HttpPost("admin/campaigns/{campaignId:int}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CampaignReviewDto>> Reject(int campaignId, [FromBody] RejectCampaignDto dto)
    {
        return Ok(await _reviewService.RejectAsync(campaignId, dto.Reason));
    }

    [HttpPost("admin/campaigns/{campaignId:int}/cancel")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Cancel(int campaignId, [FromBody] CancelCampaignDto dto)
    {
        await _reviewService.CancelAsync(campaignId, GetUserId(), dto);

        return Ok(new
        {
            campaignId,
            status = "Cancelled",
            message = "Campaign cancelled and paid pledges refund process triggered."
        });
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}