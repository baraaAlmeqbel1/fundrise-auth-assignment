using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/campaigns/{campaignId:int}/pledges")]
    [Authorize]
    public class PledgesController : ControllerBase
    {
        private readonly IPledgeService _service;

        public PledgesController(IPledgeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            int campaignId, [FromBody] CreatePledgeDto dto)
        {
            var value =
                User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                User.FindFirstValue("sub") ??
                User.FindFirstValue("id");

            if (!int.TryParse(value, out var backerId))
                return Unauthorized(new
                {
                    message = "Valid user ID was not found in the token."
                });

            try
            {
                var result = await _service.CreatePledgeAsync(
                    campaignId, backerId, dto);

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("full",
                    StringComparison.OrdinalIgnoreCase))
                    return Conflict(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }
    }
}