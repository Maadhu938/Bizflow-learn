using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Warehouse Transfer entity - transfers stock between warehouses.
    /// </summary>
    public class WarehouseTransfer : BaseEntity
    {
        public string TransferNumber { get; set; } = string.Empty;
        public DateTime TransferDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Priority { get; set; }
        public string? TransferType { get; set; }
        public string? Reason { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalQuantity { get; set; }
        public string? Notes { get; set; }
        
        // Approval workflow
        public bool IsSubmitted { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid? ApprovedById { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid SourceWarehouseId { get; set; }
        public Guid DestinationWarehouseId { get; set; }
        public Guid? RequestedById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Warehouse SourceWarehouse { get; set; } = null!;
        public Warehouse DestinationWarehouse { get; set; } = null!;
        public Employee? RequestedBy { get; set; }
        public Employee? ApprovedBy { get; set; }
        public ICollection<WarehouseTransferItem> Items { get; set; } = new List<WarehouseTransferItem>();
    }
}