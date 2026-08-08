using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Bill of Material Item entity - components of a BOM.
    /// </summary>
    public class BillOfMaterialItem
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal Quantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal? ScrapPercent { get; set; }
        public string? Operation { get; set; }
        public int? OperationSequence { get; set; }
        public string? Notes { get; set; }
        public bool IsOptional { get; set; }
        
        // Foreign keys
        public Guid BillOfMaterialsId { get; set; }
        public Guid MaterialId { get; set; }
        
        // Navigation properties
        public BillOfMaterials BillOfMaterials { get; set; } = null!;
        public Material Material { get; set; } = null!;

        public BillOfMaterialItem()
        {
            Id = Guid.NewGuid();
        }
    }
}