using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Payment entity - records payments for invoices.
    /// </summary>
    public class Payment : BaseEntity
    {
        public string PaymentNumber { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public string? PaymentType { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Currency { get; set; } = "USD";
        public decimal Amount { get; set; }
        public decimal ExchangeRate { get; set; } = 1;
        public decimal AmountInCompanyCurrency { get; set; }
        public string? Status { get; set; } = "Completed";
        public string? Notes { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? CheckNumber { get; set; }
        public DateTime? ClearedDate { get; set; }
        public bool IsCleared { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid InvoiceId { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? SupplierId { get; set; }
        public Guid? ProcessedById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Invoice Invoice { get; set; } = null!;
        public Customer? Customer { get; set; }
        public Supplier? Supplier { get; set; }
        public Employee? ProcessedBy { get; set; }
    }
}