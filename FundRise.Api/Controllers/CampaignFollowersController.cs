
using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/campaigns")]
    [Authorize(Roles = "Backer,CampaignOwner")]
    public class CampaignFollowersController : ControllerBase
    {
        private readonly ICampaignFollowerService _followerService;

        public CampaignFollowersController(
            ICampaignFollowerService followerService)
        {
            _followerService = followerService;
        }

        [HttpPost("{campaignId:int}/follow")]
        public async Task<IActionResult> Follow(int campaignId)
        {
            var userId = GetCurrentUserId();

            if (userId is null)
            {
                return Unauthorized(new
                {
                    message = "Invalid user identifier."
                });
            }

            var result = await _followerService.FollowAsync(
                userId.Value,
                campaignId);

            if (!result.Success)
            {
                if (result.Error == "Campaign not found.")
                {
                    return NotFound(new
                    {
                        message = result.Error
                    });
                }

                if (result.Error == "You are already following this campaign.")
                {
                    return Conflict(new
                    {
                        campaignId,
                        isFollowing = result.IsFollowing,
                        message = result.Error
                    });
                }

                return BadRequest(new
                {
                    message = result.Error ?? "Unable to follow campaign."
                });
            }

            return Ok(new
            {
                campaignId,
                isFollowing = result.IsFollowing,
                message = "Campaign followed successfully."
            });
        }

        [HttpDelete("{campaignId:int}/follow")]
        public async Task<IActionResult> Unfollow(int campaignId)
        {
            var userId = GetCurrentUserId();

            if (userId is null)
            {
                return Unauthorized(new
                {
                    message = "Invalid user identifier."
                });
            }

            var result = await _followerService.UnfollowAsync(
                userId.Value,
                campaignId);

            if (!result.Success)
            {
                return NotFound(new
                {
                    message = result.Error ?? "Unable to unfollow campaign."
                });
            }

            return Ok(new
            {
                campaignId,
                isFollowing = result.IsFollowing,
                message = "Campaign unfollowed successfully."
            });
        }

        [HttpGet("following")]
        public async Task<ActionResult<List<CampaignDto>>> GetFollowedCampaigns()
        {
            var userId = GetCurrentUserId();

            if (userId is null)
            {
                return Unauthorized(new
                {
                    message = "Invalid user identifier."
                });
            }

            var campaigns = await _followerService
                .GetFollowedCampaignsAsync(userId.Value);

            return Ok(campaigns);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return int.TryParse(userIdClaim, out var userId)
                ? userId
                : null;
        }
    }
}