using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Leave Request entity - employee leave applications.
    /// </summary>
    public class LeaveRequest : BaseEntity
    {
        public string RequestNumber { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string? LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalDays { get; set; }
        public string? HalfDayType { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }
        public string? EmergencyContact { get; set; }
        public string? EmergencyPhone { get; set; }
        public string? AttachmentUrl { get; set; }
        
        // Approval workflow
        public bool IsSubmitted { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid? ApprovedById { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? DepartmentId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
        public Department? Department { get; set; }
        public Employee? ApprovedBy { get; set; }
        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
    }
}
