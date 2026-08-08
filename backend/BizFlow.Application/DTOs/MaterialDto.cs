namespace BizFlow.Application.DTOs
{
    public class MaterialDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal UnitCost { get; set; }
        public int ReorderLevel { get; set; }
        public int ReorderQuantity { get; set; }
        public bool IsActive { get; set; }
        public Guid? SupplierId { get; set; }
        public string? SupplierName { get; set; }
    }

    public class CreateMaterialDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal UnitCost { get; set; }
        public int ReorderLevel { get; set; }
        public int ReorderQuantity { get; set; }
        public Guid? SupplierId { get; set; }
    }

    public class UpdateMaterialDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal UnitCost { get; set; }
        public int ReorderLevel { get; set; }
        public int ReorderQuantity { get; set; }
        public bool IsActive { get; set; }
        public Guid? SupplierId { get; set; }
    }
}
