using ProductManagement.API.Models.Entities;

namespace ProductManagement.API.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<object> GetPagedAsync(int page, int pageSize);
        Task<Category?> GetByIdAsync(int id);
        Task CreateAsync(Category category);
        Task UpdateAsync(int id, Category category);
        Task DeleteAsync(int id);
    }
}
