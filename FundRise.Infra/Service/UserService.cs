
using FundRise.Core.DTOs;
using FundRise.Core.Entities;
using FundRise.Core.Repository;
using FundRise.Core.Repostiory;
using Microsoft.AspNetCore.Identity;


namespace FundRise.Infra.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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
                CreatedAt = user.CreatedAt
            };
        }
    }
}
