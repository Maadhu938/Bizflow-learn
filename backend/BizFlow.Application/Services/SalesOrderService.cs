using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class SalesOrderService : ISalesOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SalesOrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SalesOrderDto>> GetAllSalesOrdersAsync()
        {
            var orders = await _unitOfWork.Repository<SalesOrder>().GetAllAsync();
            return _mapper.Map<IEnumerable<SalesOrderDto>>(orders);
        }

        public async Task<SalesOrderDto?> GetSalesOrderByIdAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<SalesOrder>().GetByIdAsync(id);
            return _mapper.Map<SalesOrderDto>(order);
        }

        public async Task<SalesOrderDto> CreateSalesOrderAsync(CreateSalesOrderDto createDto)
        {
            var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(createDto.CustomerId);
            if (customer == null) throw new Exception("Customer not found");

            var order = new SalesOrder
            {
                Id = Guid.NewGuid(),
                OrderNumber = GenerateOrderNumber(),
                OrderDate = DateTime.UtcNow,
                Status = "Draft",
                SubTotal = 0,
                TaxAmount = 0,
                TotalAmount = 0,
                CustomerId = createDto.CustomerId,
                QuotationId = createDto.QuotationId,
                CompanyId = Guid.Empty,
                Notes = createDto.Notes
            };

            decimal subTotal = 0;
            foreach (var itemDto in createDto.Items)
            {
                var item = new SalesOrderItem
                {
                    Id = Guid.NewGuid(),
                    MaterialId = itemDto.MaterialId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.Quantity * itemDto.UnitPrice,
                    DiscountPercent = 0,
                    DiscountAmount = 0,
                    NetPrice = itemDto.UnitPrice,
                    TaxPercent = 0,
                    TaxAmount = 0,
                    LineTotal = itemDto.Quantity * itemDto.UnitPrice,
                    DeliveredQuantity = 0,
                    PendingQuantity = itemDto.Quantity,
                    IsFullyDelivered = false,
                    SalesOrderId = order.Id
                };
                subTotal += item.LineTotal;
                await _unitOfWork.Repository<SalesOrderItem>().AddAsync(item);
            }

            order.SubTotal = subTotal;
            order.TaxAmount = subTotal * 0.1m;
            order.TotalAmount = order.SubTotal + order.TaxAmount;

            await _unitOfWork.Repository<SalesOrder>().AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<SalesOrderDto>(order);
        }

        public async Task<SalesOrderDto?> UpdateSalesOrderAsync(Guid id, UpdateSalesOrderDto updateDto)
        {
            var order = await _unitOfWork.Repository<SalesOrder>().GetByIdAsync(id);
            if (order == null) return null;

            order.RequiredDate = updateDto.RequiredDate;
            order.Notes = updateDto.Notes;
            order.Status = updateDto.Status;
            order.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<SalesOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<SalesOrderDto>(order);
        }

        public async Task<bool> DeleteSalesOrderAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<SalesOrder>().GetByIdAsync(id);
            if (order == null) return false;

            await _unitOfWork.Repository<SalesOrder>().DeleteAsync(order);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<SalesOrderDto?> ConfirmAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<SalesOrder>().GetByIdAsync(id);
            if (order == null || order.Status != "Draft") return null;

            order.Status = "Confirmed";
            order.ConfirmedDate = DateTime.UtcNow;
            await _unitOfWork.Repository<SalesOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<SalesOrderDto>(order);
        }

        public async Task<SalesOrderDto?> CancelAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<SalesOrder>().GetByIdAsync(id);
            if (order == null || order.Status == "Shipped") return null;

            order.Status = "Cancelled";
            await _unitOfWork.Repository<SalesOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<SalesOrderDto>(order);
        }

        private string GenerateOrderNumber()
        {
            return $"SO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
