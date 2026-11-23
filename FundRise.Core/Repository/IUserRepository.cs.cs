
using FundRise.Core.Entities;

namespace FundRise.Core.Repository
{
    public interface IUserRepository
    {
        Task<bool> EmailExistsAsync(string email);
        Task<Role?> GetRoleByNameAsync(string roleName);
        Task<User> CreateAsync(User user);
    }
}
