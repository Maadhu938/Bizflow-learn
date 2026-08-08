using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Warehouse entity - storage locations for inventory.
    /// </summary>
    public class Warehouse : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ManagerName { get; set; }
        public string? ManagerEmail { get; set; }
        public string? ManagerPhone { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; }
        public string? WarehouseType { get; set; }
        public decimal? Capacity { get; set; }
        public string? CapacityUnit { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? BranchId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Branch? Branch { get; set; }
        public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
        public ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();
        public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
        public ICollection<WarehouseTransfer> SourceTransfers { get; set; } = new List<WarehouseTransfer>();
        public ICollection<WarehouseTransfer> DestinationTransfers { get; set; } = new List<WarehouseTransfer>();
        public ICollection<WorkCenter> WorkCenters { get; set; } = new List<WorkCenter>();
    }
}
