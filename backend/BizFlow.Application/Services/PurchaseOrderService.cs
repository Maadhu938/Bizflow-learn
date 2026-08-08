using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PurchaseOrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PurchaseOrderDto>> GetAllPurchaseOrdersAsync()
        {
            var orders = await _unitOfWork.Repository<PurchaseOrder>().GetAllAsync();
            return _mapper.Map<IEnumerable<PurchaseOrderDto>>(orders);
        }

        public async Task<PurchaseOrderDto?> GetPurchaseOrderByIdAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<PurchaseOrder>().GetByIdAsync(id);
            return _mapper.Map<PurchaseOrderDto>(order);
        }

        public async Task<PurchaseOrderDto> CreatePurchaseOrderAsync(CreatePurchaseOrderDto createDto)
        {
            var order = new PurchaseOrder
            {
                Id = Guid.NewGuid(),
                OrderNumber = GenerateOrderNumber(),
                OrderDate = DateTime.UtcNow,
                Status = "Draft",
                SubTotal = 0,
                TaxAmount = 0,
                TotalAmount = 0,
                IsSubmitted = false,
                IsApproved = false,
                IsPartiallyReceived = false,
                IsFullyReceived = false,
                ReceivedQuantity = 0,
                CompanyId = Guid.Empty,
                SupplierId = createDto.SupplierId,
                PurchaseRequisitionId = createDto.PurchaseRequisitionId,
                ExpectedDeliveryDate = createDto.ExpectedDeliveryDate,
                Notes = createDto.Notes,
                Terms = createDto.Terms
            };

            decimal subTotal = 0;
            foreach (var itemDto in createDto.Items)
            {
                var material = await _unitOfWork.Repository<Material>().GetByIdAsync(itemDto.MaterialId);
                var item = new PurchaseOrderItem
                {
                    Id = Guid.NewGuid(),
                    MaterialId = itemDto.MaterialId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.Quantity * itemDto.UnitPrice,
                    ReceivedQuantity = 0,
                    PurchaseOrderId = order.Id
                };
                subTotal += item.TotalPrice;
                await _unitOfWork.Repository<PurchaseOrderItem>().AddAsync(item);
            }

            order.SubTotal = subTotal;
            order.TaxAmount = subTotal * 0.1m;
            order.TotalAmount = order.SubTotal + order.TaxAmount;

            await _unitOfWork.Repository<PurchaseOrder>().AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseOrderDto>(order);
        }

        public async Task<PurchaseOrderDto?> UpdatePurchaseOrderAsync(Guid id, UpdatePurchaseOrderDto updateDto)
        {
            var order = await _unitOfWork.Repository<PurchaseOrder>().GetByIdAsync(id);
            if (order == null) return null;

            order.ExpectedDeliveryDate = updateDto.ExpectedDeliveryDate;
            order.Notes = updateDto.Notes;
            order.Terms = updateDto.Terms;
            order.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<PurchaseOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseOrderDto>(order);
        }

        public async Task<bool> DeletePurchaseOrderAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<PurchaseOrder>().GetByIdAsync(id);
            if (order == null) return false;

            await _unitOfWork.Repository<PurchaseOrder>().DeleteAsync(order);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PurchaseOrderDto?> SubmitForApprovalAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<PurchaseOrder>().GetByIdAsync(id);
            if (order == null || order.IsSubmitted) return null;

            order.IsSubmitted = true;
            order.Status = "Pending Approval";
            order.SubmittedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<PurchaseOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseOrderDto>(order);
        }

        public async Task<PurchaseOrderDto?> ApproveAsync(Guid id, Guid approvedById)
        {
            var order = await _unitOfWork.Repository<PurchaseOrder>().GetByIdAsync(id);
            if (order == null || !order.IsSubmitted) return null;

            order.IsApproved = true;
            order.Status = "Approved";
            order.ApprovedAt = DateTime.UtcNow;
            order.ApprovedById = approvedById;

            await _unitOfWork.Repository<PurchaseOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseOrderDto>(order);
        }

        public async Task<PurchaseOrderDto?> RejectAsync(Guid id, string reason)
        {
            var order = await _unitOfWork.Repository<PurchaseOrder>().GetByIdAsync(id);
            if (order == null || !order.IsSubmitted) return null;

            order.IsApproved = false;
            order.Status = "Rejected";
            order.ApprovedAt = DateTime.UtcNow;
            order.InternalNotes = reason;

            await _unitOfWork.Repository<PurchaseOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseOrderDto>(order);
        }

        private string GenerateOrderNumber()
        {
            return $"PO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
