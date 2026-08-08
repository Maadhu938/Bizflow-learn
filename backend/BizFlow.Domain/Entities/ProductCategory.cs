using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Product Category entity - categorizes materials and products.
    /// </summary>
    public class ProductCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? CategoryType { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? ParentCategoryId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public ProductCategory? ParentCategory { get; set; }
        public ICollection<ProductCategory> SubCategories { get; set; } = new List<ProductCategory>();
        public ICollection<Material> Materials { get; set; } = new List<Material>();
    }
}