using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Quotation Item entity - line items for quotations.
    /// </summary>
    public class QuotationItem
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
        
        // Foreign keys
        public Guid QuotationId { get; set; }
        public Guid MaterialId { get; set; }
        
        // Navigation properties
        public Quotation Quotation { get; set; } = null!;
        public Material Material { get; set; } = null!;

        public QuotationItem()
        {
            Id = Guid.NewGuid();
        }
    }
}