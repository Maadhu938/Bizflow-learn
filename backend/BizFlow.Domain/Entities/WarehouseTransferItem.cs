using System;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Warehouse Transfer Item entity - line items for warehouse transfers.
    /// </summary>
    public class WarehouseTransferItem
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal RequestedQuantity { get; set; }
        public decimal TransferredQuantity { get; set; }
        public decimal ReceivedQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Notes { get; set; }
        public bool IsTransferred { get; set; }
        public bool IsReceived { get; set; }
        
        // Foreign keys
        public Guid WarehouseTransferId { get; set; }
        public Guid MaterialId { get; set; }
        
        // Navigation properties
        public WarehouseTransfer WarehouseTransfer { get; set; } = null!;
        public Material Material { get; set; } = null!;

        public WarehouseTransferItem()
        {
            Id = Guid.NewGuid();
        }
    }
}