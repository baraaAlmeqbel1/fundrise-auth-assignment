using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "CampaignOwner")]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignService _campaignService;
        private readonly IWebHostEnvironment _environment;

        public CampaignsController(
            ICampaignService campaignService,
            IWebHostEnvironment environment)
        {
            _campaignService = campaignService;
            _environment = environment;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            [FromForm] CreateCampaignDto dto)
        {
            var userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(userIdClaim, out var ownerId))
            {
                return Unauthorized("Invalid user identifier.");
            }

            string? uploadedFilePath = null;
            string coverImageUrl = dto.CoverImageUrl?.Trim() ?? string.Empty;

            if (dto.CoverImage is not null)
            {
                var file = dto.CoverImage;

                if (file.Length == 0)
                {
                    return BadRequest(new
                    {
                        message = "The uploaded image is empty."
                    });
                }

                const long maxFileSize = 5 * 1024 * 1024;

                if (file.Length > maxFileSize)
                {
                    return BadRequest(new
                    {
                        message = "Image size must not exceed 5 MB."
                    });
                }

                var allowedExtensions =
                    new[] { ".jpg", ".jpeg", ".png", ".webp" };

                var extension =
                    Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    return BadRequest(new
                    {
                        message = "Only JPG, JPEG, PNG, and WEBP images are allowed."
                    });
                }

                var webRoot = _environment.WebRootPath;

                if (string.IsNullOrWhiteSpace(webRoot))
                {
                    webRoot = Path.Combine(
                        _environment.ContentRootPath, "wwwroot");
                }

                var uploadDirectory = Path.Combine(
                    webRoot, "uploads", "campaigns");

                Directory.CreateDirectory(uploadDirectory);

                var fileName = $"{Guid.NewGuid():N}{extension}";
                uploadedFilePath = Path.Combine(
                    uploadDirectory, fileName);

                await using (var stream = new FileStream(
                    uploadedFilePath, FileMode.CreateNew))
                {
                    await file.CopyToAsync(stream);
                }

                coverImageUrl = $"/uploads/campaigns/{fileName}";
            }


            var result = await _campaignService.CreateAsync(
                ownerId,
                dto.Title,
                dto.Summary,
                dto.Story,
                dto.CategoryId,
                dto.Goal,
                dto.DurationDays,
                string.IsNullOrWhiteSpace(coverImageUrl)
                    ? null
                    : coverImageUrl);

            if (!result.Success || result.Data is null)
            {
                if (uploadedFilePath is not null &&
                    System.IO.File.Exists(uploadedFilePath))
                {
                    System.IO.File.Delete(uploadedFilePath);
                }

                return BadRequest(new
                {
                    message = result.Error ?? "Failed to create campaign."
                });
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

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResultDto<CampaignDto>>>
            GetPublicCampaigns(
                [FromQuery] CampaignQueryParamsDto queryParams)
        {
            if (queryParams.PageNumber < 1)
                queryParams.PageNumber = 1;

            if (queryParams.PageSize < 1)
                queryParams.PageSize = 10;

            if (queryParams.PageSize > 50)
                queryParams.PageSize = 50;

            var result =
                await _campaignService.GetPublicCampaignsAsync(queryParams);

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] UpdateCampaignDto dto)
        {
            var userIdClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(userIdClaim, out var ownerId))
                return Unauthorized(new { message = "Invalid user identifier." });

            string? uploadedFilePath = null;
            string? coverImageUrl = string.IsNullOrWhiteSpace(dto.CoverImageUrl)
                ? null
                : dto.CoverImageUrl.Trim();

            if (dto.CoverImage is not null)
            {
                var file = dto.CoverImage;

                if (file.Length == 0)
                    return BadRequest(new { message = "The uploaded image is empty." });

                const long maxFileSize = 5 * 1024 * 1024;

                if (file.Length > maxFileSize)
                    return BadRequest(new { message = "Image size must not exceed 5 MB." });

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                    return BadRequest(new
                    {
                        message = "Only JPG, JPEG, PNG, and WEBP images are allowed."
                    });

                var webRoot = _environment.WebRootPath;

                if (string.IsNullOrWhiteSpace(webRoot))
                {
                    webRoot = Path.Combine(
                        _environment.ContentRootPath, "wwwroot");
                }

                var uploadDirectory = Path.Combine(
                    webRoot, "uploads", "campaigns");

                Directory.CreateDirectory(uploadDirectory);

                var fileName = $"{Guid.NewGuid():N}{extension}";
                uploadedFilePath = Path.Combine(uploadDirectory, fileName);

                await using (var stream = new FileStream(
                    uploadedFilePath, FileMode.CreateNew))
                {
                    await file.CopyToAsync(stream);
                }

                coverImageUrl = $"/uploads/campaigns/{fileName}";
            }

            var result = await _campaignService.UpdateAsync(
                id,
                ownerId,
                dto.Title,
                dto.Summary,
                dto.Story,
                dto.CategoryId,
                dto.Goal,
                dto.DurationDays,
                coverImageUrl);

            if (!result.Success || result.Data is null)
            {
                if (uploadedFilePath is not null &&
                    System.IO.File.Exists(uploadedFilePath))
                {
                    System.IO.File.Delete(uploadedFilePath);
                }

                var message = result.Error ?? "Failed to update campaign.";

                if (message == "Campaign not found.")
                    return NotFound(new { message });

                if (message == "You can only edit your own campaigns.")
                    return StatusCode(StatusCodes.Status403Forbidden,
                        new { message });

                return BadRequest(new { message });
            }

            var c = result.Data;

            return Ok(new CampaignDto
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
            });
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CampaignDetailsDto>>
            GetCampaignDetails(int id)
        {
            var result =
                await _campaignService.GetCampaignDetailsAsync(id);

            if (result == null)
                return NotFound(new { message = "Campaign not found." });

            if (result.Status != "Live" &&
                result.Status != "Successful" &&
                result.Status != "Failed")
            {
                return NotFound(new { message = "Campaign not found." });
            }

            return Ok(result);
        }
    }
}