using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Purchase Requisition entity - internal request to purchase materials.
    /// First step in Procure-to-Pay workflow.
    /// </summary>
    public class PurchaseRequisition : BaseEntity
    {
        public string RequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string? Priority { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Purpose { get; set; }
        public string? Justification { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Currency { get; set; } = "USD";
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        
        // Approval workflow
        public bool IsSubmitted { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid? ApprovedById { get; set; }
        public int ApprovalLevel { get; set; }
        public string? ApprovalStatus { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid RequestorId { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Employee Requestor { get; set; } = null!;
        public Department? Department { get; set; }
        public Employee? ApprovedBy { get; set; }
        public PurchaseOrder? PurchaseOrder { get; set; }
        public ICollection<PurchaseRequisitionItem> Items { get; set; } = new List<PurchaseRequisitionItem>();
        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
    }
}