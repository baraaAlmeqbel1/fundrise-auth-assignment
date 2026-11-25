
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

        // FR-06
        Task<List<AdminUserResponseDto>> GetUsersAsync(
            string? search);

        Task<UserResponseDto> ChangeUserRoleAsync(
            int userId,
            string roleName,
            int adminUserId);

        Task DeactivateUserAsync(
            int userId,
            int adminUserId);
    }
}
