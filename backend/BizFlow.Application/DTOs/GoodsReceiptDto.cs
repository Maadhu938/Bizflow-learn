namespace BizFlow.Application.DTOs
{
    public class GoodsReceiptDto
    {
        public Guid Id { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string? SupplierDeliveryNote { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public bool QualityCheckRequired { get; set; }
        public bool QualityCheckPassed { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public string PurchaseOrderNumber { get; set; } = string.Empty;
        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public Guid WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public List<GoodsReceiptItemDto> Items { get; set; } = new();
    }

    public class GoodsReceiptItemDto
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal ReceivedQuantity { get; set; }
        public decimal AcceptedQuantity { get; set; }
        public decimal RejectedQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? SerialNumber { get; set; }
        public string? Notes { get; set; }
        public bool QualityCheckRequired { get; set; }
        public bool QualityCheckPassed { get; set; }
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
    }

    public class CreateGoodsReceiptDto
    {
        public Guid PurchaseOrderId { get; set; }
        public string? SupplierDeliveryNote { get; set; }
        public string? Notes { get; set; }
        public Guid WarehouseId { get; set; }
        public List<CreateGoodsReceiptItemDto> Items { get; set; } = new();
    }

    public class CreateGoodsReceiptItemDto
    {
        public int LineNumber { get; set; }
        public Guid PurchaseOrderItemId { get; set; }
        public Guid MaterialId { get; set; }
        public decimal ReceivedQuantity { get; set; }
        public decimal AcceptedQuantity { get; set; }
        public decimal RejectedQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? SerialNumber { get; set; }
        public string? Notes { get; set; }
        public bool QualityCheckRequired { get; set; }
    }

    public class UpdateGoodsReceiptDto
    {
        public string? Notes { get; set; }
        public bool QualityCheckPassed { get; set; }
    }
}
