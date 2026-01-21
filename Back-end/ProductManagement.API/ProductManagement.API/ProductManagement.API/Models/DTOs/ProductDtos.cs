
    namespace ProductManagement.API.Models.DTOs
    {
        public class ProductResponseDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = null!;
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public bool IsActive { get; set; }

            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = null!;
        }
    }

    public class CreateProductDto
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateProductDto
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

