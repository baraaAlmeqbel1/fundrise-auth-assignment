using FundRise.Core.Entities;

namespace FundRise.Core.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<(bool Success, string? Error, Category? Data)> CreateAsync(string name);
        Task<(bool Success, string? Error, Category? Data)> UpdateAsync(int id, string name);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
    }
}