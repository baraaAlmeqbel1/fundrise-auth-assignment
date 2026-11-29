using System.Security.Claims;
using FundRise.Core.DTOs;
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

       
        [HttpGet]
        [AllowAnonymous] 
        public async Task<ActionResult<PagedResultDto<CampaignDto>>> GetPublicCampaigns([FromQuery] CampaignQueryParamsDto queryParams)
        {
            if (queryParams.PageNumber < 1) queryParams.PageNumber = 1;
            if (queryParams.PageSize < 1) queryParams.PageSize = 10;
            if (queryParams.PageSize > 50) queryParams.PageSize = 50;

            var result = await _campaignService.GetPublicCampaignsAsync(queryParams);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CampaignDetailsDto>> GetCampaignDetails(int id)
        {
            var result = await _campaignService.GetCampaignDetailsAsync(id);

            if (result == null)
                return NotFound(new { message = "Campaign not found." });

            if (result.Status != "Live" && result.Status != "Successful" && result.Status != "Failed")
            {
                return NotFound(new { message = "Campaign not found." });
            }

            return Ok(result);
        }
    }
}