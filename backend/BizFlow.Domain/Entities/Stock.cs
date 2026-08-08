using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Stock entity - current inventory levels by material and warehouse.
    /// </summary>
    public class Stock
    {
        public Guid Id { get; set; }
        public decimal Quantity { get; set; }
        public decimal ReservedQuantity { get; set; }
        public decimal AvailableQuantity { get; set; }
        public decimal? MinimumStock { get; set; }
        public decimal? MaximumStock { get; set; }
        public decimal? ReorderPoint { get; set; }
        public decimal? ReorderQuantity { get; set; }
        public decimal? AverageCost { get; set; }
        public decimal? LastPurchasePrice { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? StorageLocation { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime LastMovementDate { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid MaterialId { get; set; }
        public Guid WarehouseId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Material Material { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;

        public Stock()
        {
            Id = Guid.NewGuid();
            LastMovementDate = DateTime.UtcNow;
        }
    }
}