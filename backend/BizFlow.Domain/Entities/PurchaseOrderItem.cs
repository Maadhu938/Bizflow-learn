using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Purchase Order Item entity - line items for purchase orders.
    /// </summary>
    public class PurchaseOrderItem
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetPrice { get; set; }
        public decimal TaxPercent { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? Description { get; set; }
        public string? Notes { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        
        // Receipt tracking
        public decimal ReceivedQuantity { get; set; }
        public decimal PendingQuantity { get; set; }
        public bool IsFullyReceived { get; set; }
        
        // Foreign keys
        public Guid PurchaseOrderId { get; set; }
        public Guid MaterialId { get; set; }
        public Guid? PurchaseRequisitionItemId { get; set; }
        
        // Navigation properties
        public PurchaseOrder PurchaseOrder { get; set; } = null!;
        public Material Material { get; set; } = null!;
        public PurchaseRequisitionItem? PurchaseRequisitionItem { get; set; }

        public PurchaseOrderItem()
        {
            Id = Guid.NewGuid();
        }
    }
}