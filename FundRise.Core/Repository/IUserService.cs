
using FundRise.Core.DTOs;
using Microsoft.AspNetCore.Http;

namespace FundRise.Core.Repostiory
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterBackerAsync(
            RegisterBackerDto dto);

        Task<UserResponseDto> RequestCampaignOwnerAsync(
            int userId);

        Task<UserResponseDto> UpdateProfileAsync(
            int userId,
            UpdateProfileDto dto);

        Task<UserResponseDto> UploadProfilePhotoAsync(
            int userId,
            IFormFile photo);

        // FR-06: Admin users with pagination
        Task<AdminUsersPageResponseDto> GetUsersAsync(
            string? search,
            int page = 1,
            int pageSize = 10);

        Task<UserResponseDto> ChangeUserRoleAsync(
            int userId,
            string roleName,
            int adminUserId);

        Task DeactivateUserAsync(
            int userId,
            int adminUserId);
    }
}