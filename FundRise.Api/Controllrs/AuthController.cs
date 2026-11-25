using FundRise.Core.DTOs;
using FundRise.Core.Exceptions;
using FundRise.Core.Repostiory;
using FundRise.Api.Services;
using Microsoft.AspNetCore.Mvc;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FundRise.Core.Entities;

namespace FundRise.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AuthController(IUserService userService, AppDbContext context, TokenService tokenService)
        {
            _userService = userService;
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterBackerDto dto)
        {
            try
            {
                var result = await _userService.RegisterBackerAsync(dto);
                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (EmailAlreadyExistsException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return Unauthorized(new { message = "Invalid email or password." });

            var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (verifyResult == PasswordVerificationResult.Failed)
                return Unauthorized(new { message = "Invalid email or password." });

            if (!user.IsActive)
                return Unauthorized(new { message = "Your account is deactivated." });

            var token = _tokenService.CreateToken(user, user.Role.Name);
            var configuration = HttpContext.RequestServices
      .GetRequiredService<IConfiguration>();

            var expiryValue = configuration["JwtSettings:ExpiryMinutes"];

            var expiryMinutes = double.TryParse(expiryValue, out var minutes)
                ? minutes
                : 60;

            var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);
            return Ok(new
            {
                token,
                expiresAt,
                user = new
                {
                    user.Id,
                    user.FullName,
                    user.Email,
                    user.PhoneNumber,
                    user.PhotoUrl,
                    role = user.Role.Name
                }
            });
        }

        [Microsoft.AspNetCore.Authorization.Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return Unauthorized();

            return Ok(new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.PhotoUrl,
                role = user.Role.Name
            });
        }
    }
}