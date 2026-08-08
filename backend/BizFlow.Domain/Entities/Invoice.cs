using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Invoice entity - customer and supplier invoices.
    /// </summary>
    public class Invoice : BaseEntity
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public string? InvoiceType { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Reference { get; set; }
        public string? Currency { get; set; } = "USD";
        public decimal SubTotal { get; set; }
        public decimal TaxPercent { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public string? Notes { get; set; }
        public string? Terms { get; set; }
        public string? PaymentStatus { get; set; } = "Unpaid";
        public bool IsPaid { get; set; }
        public bool IsOverdue { get; set; }
        public int? DaysOverdue { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? SupplierId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid? SalesOrderId { get; set; }
        public Guid? DeliveryId { get; set; }
        public Guid? GoodsReceiptId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Customer? Customer { get; set; }
        public Supplier? Supplier { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        public SalesOrder? SalesOrder { get; set; }
        public Delivery? Delivery { get; set; }
        public GoodsReceipt? GoodsReceipt { get; set; }
        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();
    }
}