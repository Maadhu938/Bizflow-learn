using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Quality Check entity - quality control inspections.
    /// </summary>
    public class QualityCheck : BaseEntity
    {
        public string CheckNumber { get; set; } = string.Empty;
        public DateTime CheckDate { get; set; }
        public string? CheckType { get; set; }
        public string? Status { get; set; } = "Pending";
        public string? Result { get; set; }
        public decimal? InspectedQuantity { get; set; }
        public decimal? AcceptedQuantity { get; set; }
        public decimal? RejectedQuantity { get; set; }
        public decimal? ReworkQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? InspectionCriteria { get; set; }
        public string? InspectionMethod { get; set; }
        public string? Findings { get; set; }
        public string? DefectDescription { get; set; }
        public string? Severity { get; set; }
        public string? CorrectiveAction { get; set; }
        public string? PreventiveAction { get; set; }
        public string? Notes { get; set; }
        public string? AttachmentUrl { get; set; }
        public bool IsPassed { get; set; }
        public DateTime? CompletedAt { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? ProductionOrderId { get; set; }
        public Guid? GoodsReceiptId { get; set; }
        public Guid? MaterialId { get; set; }
        public Guid? InspectedById { get; set; }
        public Guid? ApprovedById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public ProductionOrder? ProductionOrder { get; set; }
        public GoodsReceipt? GoodsReceipt { get; set; }
        public Material? Material { get; set; }
        public Employee? InspectedBy { get; set; }
        public Employee? ApprovedBy { get; set; }
    }
}