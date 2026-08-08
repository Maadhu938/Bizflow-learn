using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Sales Order Item entity - line items for sales orders.
    /// </summary>
    public class SalesOrderItem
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
        public DateTime? RequiredDate { get; set; }
        
        // Delivery tracking
        public decimal DeliveredQuantity { get; set; }
        public decimal PendingQuantity { get; set; }
        public bool IsFullyDelivered { get; set; }
        
        // Foreign keys
        public Guid SalesOrderId { get; set; }
        public Guid MaterialId { get; set; }
        public Guid? QuotationItemId { get; set; }
        
        // Navigation properties
        public SalesOrder SalesOrder { get; set; } = null!;
        public Material Material { get; set; } = null!;
        public QuotationItem? QuotationItem { get; set; }

        public SalesOrderItem()
        {
            Id = Guid.NewGuid();
        }
    }
}