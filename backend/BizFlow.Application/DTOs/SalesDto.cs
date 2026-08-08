namespace BizFlow.Application.DTOs
{
    public class CustomerDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? TaxId { get; set; }
        public string? PaymentTerms { get; set; }
        public decimal CreditLimit { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCustomerDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? TaxId { get; set; }
        public string? PaymentTerms { get; set; }
        public decimal CreditLimit { get; set; }
    }

    public class UpdateCustomerDto
    {
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? TaxId { get; set; }
        public string? PaymentTerms { get; set; }
        public decimal CreditLimit { get; set; }
        public bool IsActive { get; set; }
    }

    public class QuotationDto
    {
        public Guid Id { get; set; }
        public string QuotationNumber { get; set; } = string.Empty;
        public DateTime QuotationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Notes { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public List<QuotationItemDto> Items { get; set; } = new();
    }

    public class QuotationItemDto
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class CreateQuotationDto
    {
        public DateTime? ExpiryDate { get; set; }
        public string? Notes { get; set; }
        public Guid CustomerId { get; set; }
        public List<CreateQuotationItemDto> Items { get; set; } = new();
    }

    public class CreateQuotationItemDto
    {
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class UpdateQuotationDto
    {
        public DateTime? ExpiryDate { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class SalesOrderDto
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Notes { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public Guid? QuotationId { get; set; }
        public string? QuotationNumber { get; set; }
        public List<SalesOrderItemDto> Items { get; set; } = new();
    }

    public class SalesOrderItemDto
    {
        public Guid Id { get; set; }
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public int DeliveredQuantity { get; set; }
    }

    public class CreateSalesOrderDto
    {
        public DateTime? RequiredDate { get; set; }
        public string? Notes { get; set; }
        public Guid CustomerId { get; set; }
        public Guid? QuotationId { get; set; }
        public List<CreateSalesOrderItemDto> Items { get; set; } = new();
    }

    public class CreateSalesOrderItemDto
    {
        public Guid MaterialId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class UpdateSalesOrderDto
    {
        public DateTime? RequiredDate { get; set; }
        public string? Notes { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class DeliveryDto
    {
        public Guid Id { get; set; }
        public string DeliveryNumber { get; set; } = string.Empty;
        public DateTime DeliveryDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? ExpectedArrivalDate { get; set; }
        public DateTime? ActualArrivalDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; }
        public string? ShippingMethod { get; set; }
        public string? ShippingAddress { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalQuantity { get; set; }
        public string? Notes { get; set; }
        public string? DeliveryNotes { get; set; }
        public Guid SalesOrderId { get; set; }
        public string SalesOrderNumber { get; set; } = string.Empty;
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public Guid WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public List<DeliveryItemDto> Items { get; set; } = new();
    }

    public class DeliveryItemDto
    {
        public Guid Id { get; set; }
        public int LineNumber { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal DeliveredQuantity { get; set; }
        public string? UnitOfMeasure { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? SerialNumber { get; set; }
        public string? Notes { get; set; }
        public Guid MaterialId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
    }

    public class CreateDeliveryDto
    {
        public Guid SalesOrderId { get; set; }
        public DateTime? ExpectedArrivalDate { get; set; }
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; }
        public string? ShippingMethod { get; set; }
        public string? ShippingAddress { get; set; }
        public string? Notes { get; set; }
        public string? DeliveryNotes { get; set; }
        public Guid WarehouseId { get; set; }
        public List<CreateDeliveryItemDto> Items { get; set; } = new();
    }

    public class CreateDeliveryItemDto
    {
        public int LineNumber { get; set; }
        public Guid SalesOrderItemId { get; set; }
        public Guid MaterialId { get; set; }
        public decimal DeliveredQuantity { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? SerialNumber { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateDeliveryDto
    {
        public DateTime? ActualArrivalDate { get; set; }
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; }
        public string? Notes { get; set; }
        public string? DeliveryNotes { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
