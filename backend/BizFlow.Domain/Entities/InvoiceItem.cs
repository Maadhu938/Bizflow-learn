using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Invoice Item entity - line items for invoices.
    /// </summary>
    public class InvoiceItem
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public string? Description { get; set; }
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
        public string? Notes { get; set; }
        
        // Foreign keys
        public Guid InvoiceId { get; set; }
        public Guid? MaterialId { get; set; }
        public Guid? PurchaseOrderItemId { get; set; }
        public Guid? SalesOrderItemId { get; set; }
        
        // Navigation properties
        public Invoice Invoice { get; set; } = null!;
        public Material? Material { get; set; }
        public PurchaseOrderItem? PurchaseOrderItem { get; set; }
        public SalesOrderItem? SalesOrderItem { get; set; }

        public InvoiceItem()
        {
            Id = Guid.NewGuid();
        }
    }
}