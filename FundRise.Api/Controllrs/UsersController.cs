
using System.Security.Claims;

using FundRise.Core.Repostiory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FundRise.Core.DTOs;
namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("me/request-campaign-owner")]
        public async Task<IActionResult> RequestCampaignOwner()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user identity in token."
                });
            }

            var result =
                await _userService.RequestCampaignOwnerAsync(userId);

            return Ok(result);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile(
            [FromBody] UpdateProfileDto dto)
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user identity in token."
                });
            }

            var result = await _userService.UpdateProfileAsync(
                userId, dto);

            return Ok(result);
        }

        [HttpPost("me/photo")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMyProfilePhoto(
            [FromForm] ProfilePhotoUploadDto dto)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user identity in token."
                });
            }

            if (dto.Photo == null || dto.Photo.Length == 0)
            {
                return BadRequest(new
                {
                    message = "Please select a photo."
                });
            }

            var result = await _userService.UploadProfilePhotoAsync(
                userId,
                dto.Photo);

            return Ok(result);
        }

    }
}
