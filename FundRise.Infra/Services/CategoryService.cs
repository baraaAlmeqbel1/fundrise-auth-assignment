using FundRise.Core.Entities;
using FundRise.Core.Interfaces;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<(bool Success, string? Error, Category? Data)> CreateAsync(string name)
        {
            var normalizedName = name.Trim();

            var exists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == normalizedName.ToLower());

            if (exists)
                return (false, "Category name already exists.", null);

            var category = new Category { Name = normalizedName };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return (true, null, category);
        }

        public async Task<(bool Success, string? Error, Category? Data)> UpdateAsync(int id, string name)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return (false, "Category not found.", null);

            var normalizedName = name.Trim();

            var duplicate = await _context.Categories
                .AnyAsync(c => c.Id != id && c.Name.ToLower() == normalizedName.ToLower());

            if (duplicate)
                return (false, "Category name already exists.", null);

            category.Name = normalizedName;
            await _context.SaveChangesAsync();

            return (true, null, category);
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Campaigns)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return (false, "Category not found.");

            if (category.Campaigns.Any())
                return (false, "Cannot delete category because it is assigned to one or more campaigns.");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return (true, null);
        }
    }
}
