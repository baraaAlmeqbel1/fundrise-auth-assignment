
using FundRise.Core.DTOs;
using FundRise.Core.Entities;
using FundRise.Core.Repository;
using FundRise.Core.Exceptions;
using FundRise.Core.Repostiory;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

using static FundRise.Core.Exceptions.NotFoundException;

namespace FundRise.Infra.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher = new();
        private readonly IWebHostEnvironment _environment;

        public UserService(
            IUserRepository userRepository,
            IWebHostEnvironment environment)
        {
            _userRepository = userRepository;
            _environment = environment;
        }

        public async Task<UserResponseDto> RegisterBackerAsync(
            RegisterBackerDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _userRepository.EmailExistsAsync(email))
            {
                throw new InvalidOperationException(
                    "This email is already registered.");
            }

            var backerRole =
                await _userRepository.GetRoleByNameAsync("Backer");

            if (backerRole is null)
            {
                throw new InvalidOperationException(
                    "Backer role was not found.");
            }

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber.Trim(),
                RoleId = backerRole.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, dto.Password);

            await _userRepository.CreateAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = backerRole.Name,
                CreatedAt = user.CreatedAt,
                OwnerSince = user.OwnerSince
            };
        }

        public async Task<UserResponseDto> RequestCampaignOwnerAsync(
            int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
            {
                throw new NotFoundException("User was not found.");
            }

            if (user.Role.Name == "CampaignOwner")
            {
                throw new ConflictException(
                    "User is already a Campaign Owner.");
            }

            if (user.Role.Name != "Backer")
            {
                throw new ConflictException(
                    "Only Backers can request Campaign Owner role.");
            }

            var ownerRole =
                await _userRepository.GetRoleByNameAsync("CampaignOwner");

            if (ownerRole is null)
            {
                throw new InvalidOperationException(
                    "CampaignOwner role was not found.");
            }

            user.RoleId = ownerRole.Id;
            user.OwnerSince = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = ownerRole.Name,
                CreatedAt = user.CreatedAt,
                OwnerSince = user.OwnerSince
            };
        }

        public async Task<UserResponseDto> UpdateProfileAsync(
            int userId,
            UpdateProfileDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
            {
                throw new NotFoundException("User was not found.");
            }

            var email = dto.Email.Trim().ToLowerInvariant();

            if (await _userRepository.EmailExistsAsync(email, userId))
            {
                throw new ConflictException(
                    "This email is already registered.");
            }

            user.FullName = dto.FullName.Trim();
            user.Email = email;
            user.PhoneNumber = dto.PhoneNumber.Trim();

            await _userRepository.UpdateAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role.Name,
                CreatedAt = user.CreatedAt,
                OwnerSince = user.OwnerSince
            };
        }

        public async Task<UserResponseDto> UploadProfilePhotoAsync(
            int userId,
            IFormFile photo)
        {
            if (photo == null || photo.Length == 0)
            {
                throw new ArgumentException(
                    "Please select a photo.");
            }

            if (photo.Length > 5 * 1024 * 1024)
            {
                throw new ArgumentException(
                    "Photo size must not exceed 5 MB.");
            }

            var allowedExtensions =
                new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var extension =
                Path.GetExtension(photo.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new ArgumentException(
                    "Only JPG, JPEG, PNG, and WEBP photos are allowed.");
            }

            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
            {
                throw new NotFoundException("User was not found.");
            }

            var webRootPath = _environment.WebRootPath
                ?? Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");

            var uploadsFolder = Path.Combine(
                webRootPath,
                "uploads",
                "profile-photos");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using (var stream = new FileStream(
                filePath,
                FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            user.PhotoUrl = $"/uploads/profile-photos/{fileName}";

            await _userRepository.UpdateAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role.Name,
                CreatedAt = user.CreatedAt,
                OwnerSince = user.OwnerSince
            };
        }



        public async Task<List<AdminUserResponseDto>> GetUsersAsync(
            string? search)
        {
            var users = await _userRepository.GetAllAsync(search);

            return users.Select(user => new AdminUserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role.Name,
                PhotoUrl = user.PhotoUrl,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            }).ToList();
        }

        public async Task<UserResponseDto> ChangeUserRoleAsync(
            int userId,
            string roleName,
            int adminUserId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
            {
                throw new NotFoundException("User was not found.");
            }

            if (userId == adminUserId)
            {
                throw new ConflictException(
                    "You cannot change your own role.");
            }

            if (string.IsNullOrWhiteSpace(roleName))
            {
                throw new ArgumentException(
                    "Role name is required.");
            }

            var role = await _userRepository.GetRoleByNameAsync(
                roleName.Trim());

            if (role is null)
            {
                throw new ArgumentException(
                    "The requested role does not exist.");
            }

            user.RoleId = role.Id;

            await _userRepository.UpdateAsync(user);

            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = role.Name,
                CreatedAt = user.CreatedAt,
                OwnerSince = user.OwnerSince
            };
        }

        public async Task DeactivateUserAsync(
            int userId,
            int adminUserId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user is null)
            {
                throw new NotFoundException("User was not found.");
            }

            if (userId == adminUserId)
            {
                throw new ConflictException(
                    "You cannot deactivate your own account.");
            }

            if (!user.IsActive)
            {
                throw new ConflictException(
                    "This account is already deactivated.");
            }

            user.IsActive = false;

            await _userRepository.UpdateAsync(user);
        }

    }
}
