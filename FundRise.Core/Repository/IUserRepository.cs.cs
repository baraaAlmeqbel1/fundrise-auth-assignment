
using FundRise.Core.Entities;

namespace FundRise.Core.Repository
{
    public interface IUserRepository
    {
        Task<Role?> GetRoleByNameAsync(string roleName);

        Task<User> CreateAsync(User user);

        Task<User?> GetByIdAsync(int userId);

        Task<User> UpdateAsync(User user);

        Task<bool> EmailExistsAsync(
            string email,
            int? excludeUserId = null);

        Task<List<User>> GetAllAsync(string? search = null);

        Task<List<User>> GetPagedAsync(
            string? search,
            int page,
            int pageSize);

        Task<int> CountAsync(string? search);
    }
}