using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Purchase Order entity - official order sent to supplier.
    /// Second step in Procure-to-Pay workflow.
    /// </summary>
    public class PurchaseOrder : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Priority { get; set; }
        public string? PaymentTerms { get; set; }
        public string? DeliveryTerms { get; set; }
        public string? Currency { get; set; } = "USD";
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Notes { get; set; }
        public string? InternalNotes { get; set; }
        public string? SupplierReference { get; set; }
        public string? Terms { get; set; }
        
        // Approval workflow
        public bool IsSubmitted { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid? ApprovedById { get; set; }
        
        // Receipt status
        public bool IsPartiallyReceived { get; set; }
        public bool IsFullyReceived { get; set; }
        public decimal ReceivedQuantity { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid SupplierId { get; set; }
        public Guid? PurchaseRequisitionId { get; set; }
        public Guid? RequestorId { get; set; }
        public Guid? WarehouseId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;
        public PurchaseRequisition? PurchaseRequisition { get; set; }
        public Employee? Requestor { get; set; }
        public Employee? ApprovedBy { get; set; }
        public Warehouse? Warehouse { get; set; }
        public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
        public ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
    }
}