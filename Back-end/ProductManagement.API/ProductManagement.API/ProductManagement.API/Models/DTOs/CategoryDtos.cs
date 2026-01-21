namespace ProductManagement.API.Models.DTOs
{
    // Dùng khi tạo mới
    public class CreateCategoryDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }

    // Dùng khi cập nhật
    public class UpdateCategoryDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
