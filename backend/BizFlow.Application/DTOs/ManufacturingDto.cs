namespace BizFlow.Application.DTOs
{
    public class BillOfMaterialsDto
    {
        public Guid Id { get; set; }
        public string BomNumber { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Version { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public decimal TotalMaterialCost { get; set; }
        public decimal LaborCost { get; set; }
        public decimal OverheadCost { get; set; }
        public decimal TotalCost { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductName { get; set; }
        public List<BillOfMaterialItemDto> Items { get; set; } = new();
    }

    public class BillOfMaterialItemDto
    {
        public Guid Id { get; set; }
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public int Sequence { get; set; }
    }

    public class CreateBillOfMaterialsDto
    {
        public string? Description { get; set; }
        public string Version { get; set; } = "1.0";
        public decimal LaborCost { get; set; }
        public decimal OverheadCost { get; set; }
        public Guid? ProductId { get; set; }
        public List<CreateBillOfMaterialItemDto> Items { get; set; } = new();
    }

    public class CreateBillOfMaterialItemDto
    {
        public Guid MaterialId { get; set; }
        public decimal Quantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal UnitCost { get; set; }
        public int Sequence { get; set; }
    }

    public class ProductionOrderDto
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? PlannedStartDate { get; set; }
        public DateTime? PlannedEndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PlannedQuantity { get; set; }
        public int ProducedQuantity { get; set; }
        public int RejectedQuantity { get; set; }
        public string? Notes { get; set; }
        public Guid? BillOfMaterialsId { get; set; }
        public string? BomNumber { get; set; }
        public Guid? WorkCenterId { get; set; }
        public string? WorkCenterName { get; set; }
        public List<ProductionOrderItemDto> Items { get; set; } = new();
    }

    public class ProductionOrderItemDto
    {
        public Guid Id { get; set; }
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public decimal PlannedQuantity { get; set; }
        public decimal ConsumedQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
    }

    public class CreateProductionOrderDto
    {
        public DateTime? PlannedStartDate { get; set; }
        public DateTime? PlannedEndDate { get; set; }
        public int PlannedQuantity { get; set; }
        public string? Notes { get; set; }
        public Guid? BillOfMaterialsId { get; set; }
        public Guid? WorkCenterId { get; set; }
    }

    public class UpdateProductionOrderDto
    {
        public DateTime? PlannedStartDate { get; set; }
        public DateTime? PlannedEndDate { get; set; }
        public string? Notes { get; set; }
    }

    public class WorkCenterDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public decimal CapacityPerHour { get; set; }
        public decimal CostPerHour { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateWorkCenterDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public decimal CapacityPerHour { get; set; }
        public decimal CostPerHour { get; set; }
    }

    public class UpdateWorkCenterDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public decimal CapacityPerHour { get; set; }
        public decimal CostPerHour { get; set; }
        public bool IsActive { get; set; }
    }

    public class QualityCheckDto
    {
        public Guid Id { get; set; }
        public string CheckNumber { get; set; } = string.Empty;
        public DateTime CheckDate { get; set; }
        public string CheckType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int InspectedQuantity { get; set; }
        public int PassedQuantity { get; set; }
        public int FailedQuantity { get; set; }
        public string? Notes { get; set; }
        public Guid? ProductionOrderId { get; set; }
        public string? ProductionOrderNumber { get; set; }
        public Guid? CheckedById { get; set; }
        public string? CheckedByName { get; set; }
    }

    public class CreateQualityCheckDto
    {
        public string CheckType { get; set; } = string.Empty;
        public int InspectedQuantity { get; set; }
        public int PassedQuantity { get; set; }
        public int FailedQuantity { get; set; }
        public string? Notes { get; set; }
        public Guid? ProductionOrderId { get; set; }
    }
}
