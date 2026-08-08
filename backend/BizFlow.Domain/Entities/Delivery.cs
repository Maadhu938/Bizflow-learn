using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Delivery entity - customer deliveries.
    /// </summary>
    public class Delivery : BaseEntity
    {
        public string DeliveryNumber { get; set; } = string.Empty;
        public DateTime DeliveryDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? ExpectedArrivalDate { get; set; }
        public DateTime? ActualArrivalDate { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; }
        public string? ShippingMethod { get; set; }
        public string? ShippingAddress { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalWeight { get; set; }
        public string? WeightUnit { get; set; }
        public string? Notes { get; set; }
        public string? DeliveryNotes { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid SalesOrderId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid? ShippedById { get; set; }
        public Guid? DeliveredById { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public SalesOrder SalesOrder { get; set; } = null!;
        public Customer Customer { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public Employee? ShippedBy { get; set; }
        public Employee? DeliveredBy { get; set; }
        public ICollection<DeliveryItem> Items { get; set; } = new List<DeliveryItem>();
    }
}