using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Production Order Item entity - materials consumed in production.
    /// </summary>
    public class ProductionOrderItem
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal PlannedQuantity { get; set; }
        public decimal IssuedQuantity { get; set; }
        public decimal ConsumedQuantity { get; set; }
        public decimal ReturnedQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? TotalCost { get; set; }
        public string? Operation { get; set; }
        public string? Notes { get; set; }
        public bool IsIssued { get; set; }
        public bool IsConsumed { get; set; }
        
        // Foreign keys
        public Guid ProductionOrderId { get; set; }
        public Guid MaterialId { get; set; }
        public Guid? BillOfMaterialItemId { get; set; }
        
        // Navigation properties
        public ProductionOrder ProductionOrder { get; set; } = null!;
        public Material Material { get; set; } = null!;
        public BillOfMaterialItem? BillOfMaterialItem { get; set; }

        public ProductionOrderItem()
        {
            Id = Guid.NewGuid();
        }
    }
}