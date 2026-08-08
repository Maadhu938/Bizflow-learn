using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Bill of Materials entity - product recipe/composition.
    /// </summary>
    public class BillOfMaterials : BaseEntity
    {
        public string BOMNumber { get; set; } = string.Empty;
        public string? Version { get; set; }
        public string? Description { get; set; }
        public string? BOMType { get; set; }
        public decimal? Quantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; }
        public decimal? StandardCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? OverheadCost { get; set; }
        public decimal? TotalCost { get; set; }
        public string? Routing { get; set; }
        public decimal? SetupTime { get; set; }
        public decimal? RunTime { get; set; }
        public string? Notes { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid ProductId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Material Product { get; set; } = null!;
        public ICollection<BillOfMaterialItem> Items { get; set; } = new List<BillOfMaterialItem>();
        public ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();
    }
}