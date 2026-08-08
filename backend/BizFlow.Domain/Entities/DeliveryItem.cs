using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Delivery Item entity - line items for deliveries.
    /// </summary>
    public class DeliveryItem
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal DeliveredQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? SerialNumber { get; set; }
        public string? Notes { get; set; }
        
        // Foreign keys
        public Guid DeliveryId { get; set; }
        public Guid SalesOrderItemId { get; set; }
        public Guid MaterialId { get; set; }
        
        // Navigation properties
        public Delivery Delivery { get; set; } = null!;
        public SalesOrderItem SalesOrderItem { get; set; } = null!;
        public Material Material { get; set; } = null!;

        public DeliveryItem()
        {
            Id = Guid.NewGuid();
        }
    }
}