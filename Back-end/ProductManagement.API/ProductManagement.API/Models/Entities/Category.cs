using System;
using System.Collections.Generic;

namespace ProductManagement.API.Models.Entities
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }

        // Navigation property
        public ICollection<Product>? Products { get; set; }
    }
}
