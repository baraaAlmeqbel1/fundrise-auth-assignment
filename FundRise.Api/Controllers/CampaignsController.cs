using System.Security.Claims;
using FundRise.Api.DTOs.Campaigns;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "CampaignOwner")]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignService _campaignService;

        public CampaignsController(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCampaignDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (!int.TryParse(userIdClaim, out var ownerId))
            {
                return Unauthorized("Invalid user identifier.");
            }

            var result = await _campaignService.CreateAsync(
                ownerId,
                dto.Title,
                dto.Summary,
                dto.Story,
                dto.CategoryId,
                dto.Goal,
                dto.DurationDays,
                dto.CoverImageUrl);

            if (!result.Success || result.Data is null)
            {
                return BadRequest(new { message = result.Error ?? "Failed to create campaign." });
            }

            var c = result.Data;
            var response = new CampaignDto
            {
                Id = c.Id,
                OwnerId = c.OwnerId,
                CategoryId = c.CategoryId,
                Title = c.Title,
                Summary = c.Summary,
                Story = c.Story,
                Goal = c.Goal,
                RaisedAmount = c.RaisedAmount,
                BackersCount = c.BackersCount,
                DurationDays = c.DurationDays,
                CoverImageUrl = c.CoverImageUrl ?? string.Empty,
                Status = c.Status.ToString()
            };

            return CreatedAtAction(nameof(Create), new { id = response.Id }, response);
        }
    }
}
