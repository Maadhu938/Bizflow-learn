using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Work Center entity - production workstations/machines.
    /// </summary>
    public class WorkCenter : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? WorkCenterType { get; set; }
        public string? Department { get; set; }
        public string? Location { get; set; }
        public string? Status { get; set; } = "Active";
        public decimal? CapacityPerHour { get; set; }
        public string? CapacityUnit { get; set; }
        public decimal? SetupTime { get; set; }
        public decimal? RunTime { get; set; }
        public decimal? LaborRate { get; set; }
        public decimal? OverheadRate { get; set; }
        public decimal? CostPerHour { get; set; }
        public string? MachineCode { get; set; }
        public string? MachineName { get; set; }
        public string? MachineModel { get; set; }
        public string? MachineSerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? PurchaseCost { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Notes { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid? WarehouseId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Warehouse? Warehouse { get; set; }
        public ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();
    }
}