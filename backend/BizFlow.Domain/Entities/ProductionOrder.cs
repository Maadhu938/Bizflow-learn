using System;
using System.Collections.Generic;

namespace BizFlow.Domain.Entities
{
    /// <summary>
    /// Production Order entity - manufacturing work orders.
    /// </summary>
    public class ProductionOrder : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? PlannedStartDate { get; set; }
        public DateTime? PlannedEndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? Priority { get; set; }
        public decimal PlannedQuantity { get; set; }
        public decimal ProducedQuantity { get; set; }
        public decimal RejectedQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
        public string? Notes { get; set; }
        public string? ProductionNotes { get; set; }
        
        // Progress
        public decimal ProgressPercent { get; set; }
        public bool IsStarted { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsClosed { get; set; }
        
        // Foreign keys
        public Guid CompanyId { get; set; }
        public Guid ProductId { get; set; }
        public Guid? BillOfMaterialsId { get; set; }
        public Guid? SalesOrderId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? WorkCenterId { get; set; }
        public Guid? SupervisorId { get; set; }
        
        // Navigation properties
        public Company Company { get; set; } = null!;
        public Material Product { get; set; } = null!;
        public BillOfMaterials? BillOfMaterials { get; set; }
        public SalesOrder? SalesOrder { get; set; }
        public Warehouse? Warehouse { get; set; }
        public WorkCenter? WorkCenter { get; set; }
        public Employee? Supervisor { get; set; }
        public ICollection<ProductionOrderItem> Items { get; set; } = new List<ProductionOrderItem>();
        public ICollection<QualityCheck> QualityChecks { get; set; } = new List<QualityCheck>();
    }
}