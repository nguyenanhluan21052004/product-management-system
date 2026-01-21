using Microsoft.AspNetCore.Mvc;
using ProductManagement.API.Models.Entities;
using ProductManagement.API.Services.Interfaces;

namespace ProductManagement.API.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        // Lấy danh sách Category có phân trang
        [HttpGet]
        public async Task<IActionResult> GetAll(
            int page = 1,
            int pageSize = 10)
        {
            var result = await _service.GetPagedAsync(page, pageSize);
            return Ok(result);
        }

        // Lấy Category theo Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _service.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy loại sản phẩm"
                });
            }

            return Ok(category);
        }

        // Thêm mới Category
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category category)
        {
            await _service.CreateAsync(category);

            return Ok(new
            {
                message = "Thêm loại sản phẩm thành công"
            });
        }

        // Cập nhật Category
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            try
            {
                await _service.UpdateAsync(id, category);
                return Ok(new
                {
                    message = "Cập nhật loại sản phẩm thành công"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // Xóa Category
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(new
                {
                    message = "Xóa loại sản phẩm thành công"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
