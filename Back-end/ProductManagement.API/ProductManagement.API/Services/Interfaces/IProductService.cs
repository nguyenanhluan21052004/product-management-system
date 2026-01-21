using ProductManagement.API.Models.DTOs;

namespace ProductManagement.API.Services.Interfaces
{
    public interface IProductService
    {
        Task<object> GetPagedAsync(int page, int pageSize);
        Task CreateAsync(CreateProductDto dto);
        Task UpdateAsync(int id, UpdateProductDto dto);
        Task DeleteAsync(int id);
    }
}
