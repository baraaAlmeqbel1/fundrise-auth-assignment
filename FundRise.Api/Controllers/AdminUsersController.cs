
using System.Security.Claims;
using FundRise.Core.DTOs;
using FundRise.Core.Repostiory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public AdminUsersController(IUserService userService)
        {
            _userService = userService;
        }

        private bool TryGetAdminId(out int adminId)
        {
            var idValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(idValue, out adminId);
        }

        // GET: /api/admin/users?search=ahmad
        [HttpGet]
        public async Task<IActionResult> GetUsers(
            [FromQuery] string? search)
        {
            var users = await _userService.GetUsersAsync(search);

            return Ok(users);
        }

        // PUT: /api/admin/users/5/role
        [HttpPut("{id:int}/role")]
        public async Task<IActionResult> ChangeUserRole(
            int id,
            [FromBody] ChangeUserRoleDto dto)
        {
            if (!TryGetAdminId(out var adminId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user identity in token."
                });
            }

            var result = await _userService.ChangeUserRoleAsync(
                id,
                dto.RoleName,
                adminId);

            return Ok(result);
        }

        // PATCH: /api/admin/users/5/deactivate
        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            if (!TryGetAdminId(out var adminId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user identity in token."
                });
            }

            await _userService.DeactivateUserAsync(id, adminId);

            return Ok(new
            {
                message = "User account has been deactivated.",
                userId = id,
                isActive = false
            });
        }
    }
}
