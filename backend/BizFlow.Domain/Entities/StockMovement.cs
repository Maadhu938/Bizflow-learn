using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Stock Movement entity - tracks all inventory transactions.
    /// </summary>
    public class StockMovement : BaseEntity
    {
        public string MovementNumber { get; set; } = string.Empty;
        public DateTime MovementDate { get; set; }
        public string MovementType { get; set; } = string.Empty;
        public string? ReferenceType { get; set; }
        public string? ReferenceNumber { get; set; }
        public Guid? ReferenceId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Notes { get; set; }
        public decimal StockBefore { get; set; }
        public decimal StockAfter { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid MaterialId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid? SourceWarehouseId { get; set; }
        public Guid? DestinationWarehouseId { get; set; }
        public Guid? GoodsReceiptItemId { get; set; }
        public Guid? DeliveryItemId { get; set; }
        public Guid? ProductionOrderId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Material Material { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public Warehouse? SourceWarehouse { get; set; }
        public Warehouse? DestinationWarehouse { get; set; }
        public GoodsReceiptItem? GoodsReceiptItem { get; set; }
    }
}