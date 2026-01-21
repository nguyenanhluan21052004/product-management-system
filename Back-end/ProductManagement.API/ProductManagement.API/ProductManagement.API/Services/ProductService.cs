using ProductManagement.API.Models.Entities;
using ProductManagement.API.Models.DTOs;
using ProductManagement.API.Repositories.Interfaces;
using ProductManagement.API.Services.Interfaces;

namespace ProductManagement.API.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductService(
            IProductRepository productRepo,
            ICategoryRepository categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        // Lấy danh sách Product có phân trang (TRẢ DTO – KHÔNG TRẢ ENTITY)
        public async Task<object> GetPagedAsync(int page, int pageSize)
        {
            var products = await _productRepo.GetAllAsync(page, pageSize);
            var total = await _productRepo.CountAsync();

            // Map Entity -> DTO để tránh vòng lặp JSON
            var data = products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Quantity = p.Quantity,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : ""
            });

            return new
            {
                TrangHienTai = page,
                KichThuocTrang = pageSize,
                TongSoBanGhi = total,
                TongSoTrang = (int)Math.Ceiling(total / (double)pageSize),
                DuLieu = data
            };
        }

        // Thêm mới Product
        public async Task CreateAsync(CreateProductDto dto)
        {
            // Kiểm tra Category tồn tại
            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null)
                throw new Exception("Loại sản phẩm không tồn tại");

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CategoryId = dto.CategoryId,
                Description = dto.Description,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            await _productRepo.AddAsync(product);
        }

        // Cập nhật Product
        public async Task UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                throw new Exception("Không tìm thấy sản phẩm");

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;
            product.CategoryId = dto.CategoryId;
            product.Description = dto.Description;
            product.IsActive = dto.IsActive;

            await _productRepo.UpdateAsync(product);
        }

        // Xóa Product
        public async Task DeleteAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                throw new Exception("Không tìm thấy sản phẩm");

            await _productRepo.DeleteAsync(product);
        }
    }
}
