using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Goods Receipt Item entity - line items for goods receipts.
    /// </summary>
    public class GoodsReceiptItem
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal ReceivedQuantity { get; set; }
        public decimal AcceptedQuantity { get; set; }
        public decimal RejectedQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? SerialNumber { get; set; }
        public string? Notes { get; set; }
        
        // Quality check
        public bool QualityCheckRequired { get; set; }
        public bool QualityCheckPassed { get; set; }
        public string? QualityCheckNotes { get; set; }
        public string? RejectionReason { get; set; }
        
        // Foreign keys
        public Guid GoodsReceiptId { get; set; }
        public Guid PurchaseOrderItemId { get; set; }
        public Guid MaterialId { get; set; }
        
        // Navigation properties
        public GoodsReceipt GoodsReceipt { get; set; } = null!;
        public PurchaseOrderItem PurchaseOrderItem { get; set; } = null!;
        public Material Material { get; set; } = null!;

        public GoodsReceiptItem()
        {
            Id = Guid.NewGuid();
        }
    }
}