
using FundRise.Core.DTOs;
using FundRise.Core.Exceptions;
using FundRise.Core.Repository;
using FundRise.Core.Repostiory;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterBackerDto dto)
        {
            try
            {
                var result =
                    await _userService.RegisterBackerAsync(dto);

                return StatusCode(
                    StatusCodes.Status201Created, result);
            }
            catch (EmailAlreadyExistsException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}