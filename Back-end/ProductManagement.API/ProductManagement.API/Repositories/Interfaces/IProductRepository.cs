using ProductManagement.API.Models.Entities;

namespace ProductManagement.API.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize);
        Task<int> CountAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
        Task<bool> ExistsByCategoryIdAsync(int categoryId);
    }
}
