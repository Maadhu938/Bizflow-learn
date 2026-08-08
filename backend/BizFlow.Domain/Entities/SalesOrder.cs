using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Sales Order entity - customer orders.
    /// </summary>
    public class SalesOrder : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? RequiredDate { get; set; }
        public DateTime? ConfirmedDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Priority { get; set; }
        public string? CustomerReference { get; set; }
        public string? Currency { get; set; } = "USD";
        public decimal SubTotal { get; set; }
        public decimal TaxPercent { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Notes { get; set; }
        public string? TermsAndConditions { get; set; }
        public string? ShippingAddress { get; set; }
        public string? BillingAddress { get; set; }
        
        // Delivery status
        public bool IsPartiallyDelivered { get; set; }
        public bool IsFullyDelivered { get; set; }
        public decimal DeliveredQuantity { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid? QuotationId { get; set; }
        public Guid? SalesPersonId { get; set; }
        public Guid? WarehouseId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Customer Customer { get; set; } = null!;
        public Quotation? Quotation { get; set; }
        public Employee? SalesPerson { get; set; }
        public Warehouse? Warehouse { get; set; }
        public ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();
        public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}