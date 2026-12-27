
using FundRise.Core.Entities;
using FundRise.Core.Repository;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == roleName);
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<User> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<bool> EmailExistsAsync(
            string email,
            int? excludeUserId = null)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();

            return await _context.Users.AnyAsync(u =>
                u.Email.ToLower() == normalizedEmail &&
                (!excludeUserId.HasValue ||
                 u.Id != excludeUserId.Value));
        }

        private IQueryable<User> BuildUsersQuery(string? search)
        {
            var query = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();

                query = query.Where(u =>
                    u.FullName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term));
            }

            return query;
        }

        public async Task<List<User>> GetAllAsync(
            string? search = null)
        {
            return await BuildUsersQuery(search)
                .Include(u => u.Role)
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        public async Task<List<User>> GetPagedAsync(
            string? search,
            int page,
            int pageSize)
        {
            return await BuildUsersQuery(search)
                .Include(u => u.Role)
                .OrderBy(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountAsync(string? search)
        {
            return await BuildUsersQuery(search)
                .CountAsync();
        }
    }
}