using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Purchase Requisition Item entity - line items for purchase requisitions.
    /// </summary>
    public class PurchaseRequisitionItem
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal Quantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal EstimatedUnitPrice { get; set; }
        public decimal EstimatedTotalPrice { get; set; }
        public string? Description { get; set; }
        public string? Notes { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid? ApprovedById { get; set; }
        
        // Foreign keys
        public Guid PurchaseRequisitionId { get; set; }
        public Guid MaterialId { get; set; }
        
        // Navigation properties
        public PurchaseRequisition PurchaseRequisition { get; set; } = null!;
        public Material Material { get; set; } = null!;
        public Employee? ApprovedBy { get; set; }

        public PurchaseRequisitionItem()
        {
            Id = Guid.NewGuid();
        }
    }
}