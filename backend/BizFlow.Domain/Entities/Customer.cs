using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Customer entity - customers for sales.
    /// </summary>
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? LegalName { get; set; }
        public string? TaxId { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? CustomerType { get; set; }
        public string? Industry { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? PaymentTerms { get; set; }
        public string? Currency { get; set; } = "USD";
        public decimal? CreditLimit { get; set; }
        public decimal? CurrentBalance { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? Status { get; set; } = "Active";
        public bool IsActive { get; set; } = true;
        public string? Rating { get; set; }
        public string? Notes { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
        public ICollection<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();
        public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}