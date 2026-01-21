using ProductManagement.API.Models.Entities;
using ProductManagement.API.Repositories;
using ProductManagement.API.Repositories.Interfaces;
using ProductManagement.API.Services.Interfaces;

namespace ProductManagement.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IProductRepository _productRepository;

        public CategoryService(ICategoryRepository repository, IProductRepository productRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
        }

        // Lấy danh sách Category có phân trang
        public async Task<object> GetPagedAsync(int page, int pageSize)
        {
            var data = await _repository.GetAllAsync(page, pageSize);
            var total = await _repository.CountAsync();

            return new
            {
                TrangHienTai = page,
                KichThuocTrang = pageSize,
                TongSoBanGhi = total,
                TongSoTrang = (int)Math.Ceiling(total / (double)pageSize),
                DuLieu = data
            };
        }

        // Lấy Category theo Id
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // Thêm mới Category
        public async Task CreateAsync(Category category)
        {
            // Gán giá trị mặc định khi tạo mới
            category.CreatedAt = DateTime.Now;
            category.IsActive = true;

            // Lưu xuống database
            await _repository.AddAsync(category);
        }

        // Cập nhật Category
        public async Task UpdateAsync(int id, Category category)
        {
            // Kiểm tra tồn tại
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new Exception("Không tìm thấy loại sản phẩm");

            // Cập nhật thông tin
            existing.Name = category.Name;
            existing.Description = category.Description;
            existing.IsActive = category.IsActive;

            // Lưu thay đổi xuống DB
            await _repository.UpdateAsync(existing);
        }

        // Xóa Category
       
        public async Task DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
                throw new Exception("Không tìm thấy loại sản phẩm");

            // Không cho xóa nếu còn sản phẩm
            if (await _productRepository.ExistsByCategoryIdAsync(id))
                throw new Exception("Không thể xóa vì loại sản phẩm đang có sản phẩm");

            await _repository.DeleteAsync(category);
        }

    }
}
