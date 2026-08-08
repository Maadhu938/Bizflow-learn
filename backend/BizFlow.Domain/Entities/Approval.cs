using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Approval entity - tracks approval workflow for documents.
    /// </summary>
    public class Approval : BaseEntity
    {
        public string EntityType { get; set; } = string.Empty;
        public Guid EntityId { get; set; }
        public int ApprovalLevel { get; set; }
        public string? Status { get; set; } = "Pending";
        public string? Action { get; set; }
        public string? Comments { get; set; }
        public DateTime? ActionDate { get; set; }
        public bool IsCurrentLevel { get; set; }
        public string? RequiredRole { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? ApproverId { get; set; }
        public Guid? RequestedById { get; set; }
        public Guid? PurchaseRequisitionId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid? LeaveRequestId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Employee? Approver { get; set; }
        public Employee? RequestedBy { get; set; }
        public PurchaseRequisition? PurchaseRequisition { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        public LeaveRequest? LeaveRequest { get; set; }
    }
}