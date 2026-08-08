using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Journal Entry entity - accounting entries for double-entry bookkeeping.
    /// </summary>
    public class JournalEntry : BaseEntity
    {
        public string EntryNumber { get; set; } = string.Empty;
        public DateTime EntryDate { get; set; }
        public string? EntryType { get; set; }
        public string? ReferenceType { get; set; }
        public string? ReferenceNumber { get; set; }
        public Guid? ReferenceId { get; set; }
        public string? AccountCode { get; set; }
        public string? AccountName { get; set; }
        public string? Description { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Currency { get; set; } = "USD";
        public decimal ExchangeRate { get; set; } = 1;
        public string? Notes { get; set; }
        public bool IsPosted { get; set; }
        public DateTime? PostedAt { get; set; }
        public Guid? PostedById { get; set; }
        public bool IsReversed { get; set; }
        public Guid? ReversedEntryId { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? InvoiceId { get; set; }
        public Guid? PaymentId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Invoice? Invoice { get; set; }
        public Payment? Payment { get; set; }
        public Employee? PostedBy { get; set; }
    }
}