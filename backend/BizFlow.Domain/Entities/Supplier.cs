using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Supplier entity - vendors and suppliers for procurement.
    /// </summary>
    public class Supplier : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? LegalName { get; set; }
        public string? TaxId { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? SupplierType { get; set; }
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
        public int? LeadTimeDays { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? BankSwiftCode { get; set; }
        public string? Status { get; set; } = "Active";
        public bool IsActive { get; set; } = true;
        public string? Rating { get; set; }
        public string? Notes { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid? ApprovedById { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Employee? ApprovedBy { get; set; }
        public ICollection<Material> Materials { get; set; } = new List<Material>();
        public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}