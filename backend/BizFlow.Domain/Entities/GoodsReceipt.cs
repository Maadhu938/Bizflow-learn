using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Goods Receipt entity - records receipt of goods from suppliers.
    /// Third step in Procure-to-Pay workflow.
    /// </summary>
    public class GoodsReceipt : BaseEntity
    {
        public string ReceiptNumber { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string? SupplierDeliveryNote { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Notes { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        
        // Quality check
        public bool QualityCheckRequired { get; set; }
        public bool QualityCheckPassed { get; set; }
        public DateTime? QualityCheckedAt { get; set; }
        public Guid? QualityCheckedById { get; set; }
        public string? QualityCheckNotes { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public Guid SupplierId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid? ReceivedById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public PurchaseOrder PurchaseOrder { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public Employee? ReceivedBy { get; set; }
        public ICollection<GoodsReceiptItem> Items { get; set; } = new List<GoodsReceiptItem>();
        public ICollection<QualityCheck> QualityChecks { get; set; } = new List<QualityCheck>();
    }
}
