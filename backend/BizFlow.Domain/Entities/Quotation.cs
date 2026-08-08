using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Quotation entity - sales quotations for customers.
    /// </summary>
    public class Quotation : BaseEntity
    {
        public string QuotationNumber { get; set; } = string.Empty;
        public DateTime QuotationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Subject { get; set; }
        public string? Description { get; set; }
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
        public bool IsConverted { get; set; }
        public DateTime? ConvertedAt { get; set; }
        public Guid? ConvertedToSalesOrderId { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid? SalesPersonId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Customer Customer { get; set; } = null!;
        public Employee? SalesPerson { get; set; }
        public SalesOrder? ConvertedToSalesOrder { get; set; }
        public ICollection<QuotationItem> Items { get; set; } = new List<QuotationItem>();
    }
}