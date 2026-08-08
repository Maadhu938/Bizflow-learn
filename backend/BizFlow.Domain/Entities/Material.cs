using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Material entity - raw materials and products for procurement.
    /// </summary>
    public class Material : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? MaterialType { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal? StandardCost { get; set; }
        public decimal? LastPurchasePrice { get; set; }
        public string? Barcode { get; set; }
        public string? SKU { get; set; }
        public decimal? Weight { get; set; }
        public string? WeightUnit { get; set; }
        public decimal? Volume { get; set; }
        public string? VolumeUnit { get; set; }
        public decimal? ReorderLevel { get; set; }
        public decimal? ReorderQuantity { get; set; }
        public decimal? SafetyStock { get; set; }
        public decimal? LeadTimeDays { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPurchasable { get; set; } = true;
        public bool IsSellable { get; set; }
        public bool IsStockable { get; set; } = true;
        public string? Specifications { get; set; }
        public string? Notes { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? PreferredSupplierId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public ProductCategory? Category { get; set; }
        public Supplier? PreferredSupplier { get; set; }
        public ICollection<PurchaseRequisitionItem> PurchaseRequisitionItems { get; set; } = new List<PurchaseRequisitionItem>();
        public ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();
        public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
        public ICollection<BillOfMaterialItem> BillOfMaterialItems { get; set; } = new List<BillOfMaterialItem>();
        public ICollection<QuotationItem> QuotationItems { get; set; } = new List<QuotationItem>();
        public ICollection<SalesOrderItem> SalesOrderItems { get; set; } = new List<SalesOrderItem>();
    }
}