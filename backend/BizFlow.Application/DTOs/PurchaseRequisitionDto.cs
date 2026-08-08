namespace BizFlow.Application.DTOs
{
    public class PurchaseRequisitionDto
    {
        public Guid Id { get; set; }
        public string RequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Priority { get; set; }
        public string? Notes { get; set; }
        public decimal TotalAmount { get; set; }
        public Guid? RequestedById { get; set; }
        public string? RequestedByName { get; set; }
        public Guid? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public List<PurchaseRequisitionItemDto> Items { get; set; } = new();
    }

    public class PurchaseRequisitionItemDto
    {
        public Guid Id { get; set; }
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Notes { get; set; }
    }

    public class CreatePurchaseRequisitionDto
    {
        public DateTime? RequiredDate { get; set; }
        public string? Priority { get; set; }
        public string? Notes { get; set; }
        public Guid RequestorId { get; set; }
        public List<CreatePurchaseRequisitionItemDto> Items { get; set; } = new();
    }

    public class CreatePurchaseRequisitionItemDto
    {
        public Guid MaterialId { get; set; }
        public int Quantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal EstimatedUnitPrice { get; set; }
        public decimal EstimatedTotalPrice { get; set; }
        public string? Description { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdatePurchaseRequisitionDto
    {
        public DateTime? RequiredDate { get; set; }
        public string? Priority { get; set; }
        public string? Notes { get; set; }
    }

    public class ApprovePurchaseRequisitionDto
    {
        public string? Comments { get; set; }
    }
}
