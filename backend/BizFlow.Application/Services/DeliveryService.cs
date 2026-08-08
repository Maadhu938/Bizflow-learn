using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeliveryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DeliveryDto>> GetAllDeliveriesAsync()
        {
            var deliveries = await _unitOfWork.Repository<Delivery>().GetAllAsync();
            return _mapper.Map<IEnumerable<DeliveryDto>>(deliveries);
        }

        public async Task<DeliveryDto?> GetDeliveryByIdAsync(Guid id)
        {
            var delivery = await _unitOfWork.Repository<Delivery>().GetByIdAsync(id);
            return _mapper.Map<DeliveryDto>(delivery);
        }

        public async Task<DeliveryDto> CreateDeliveryAsync(CreateDeliveryDto createDto)
        {
            var salesOrder = await _unitOfWork.Repository<SalesOrder>().GetByIdAsync(createDto.SalesOrderId);
            if (salesOrder == null) throw new Exception("Sales Order not found");

            var delivery = new Delivery
            {
                Id = Guid.NewGuid(),
                DeliveryNumber = GenerateDeliveryNumber(),
                DeliveryDate = DateTime.UtcNow,
                Status = "Draft",
                SalesOrderId = createDto.SalesOrderId,
                CustomerId = salesOrder.CustomerId,
                WarehouseId = createDto.WarehouseId,
                CompanyId = Guid.Empty,
                TrackingNumber = createDto.TrackingNumber,
                Carrier = createDto.Carrier,
                ShippingMethod = createDto.ShippingMethod,
                ShippingAddress = createDto.ShippingAddress,
                Notes = createDto.Notes,
                DeliveryNotes = createDto.DeliveryNotes,
                ExpectedArrivalDate = createDto.ExpectedArrivalDate,
                TotalItems = createDto.Items.Count,
                TotalQuantity = createDto.Items.Sum(i => i.DeliveredQuantity)
            };

            foreach (var itemDto in createDto.Items)
            {
                var item = new DeliveryItem
                {
                    Id = Guid.NewGuid(),
                    LineNumber = itemDto.LineNumber,
                    OrderedQuantity = 0,
                    DeliveredQuantity = itemDto.DeliveredQuantity,
                    BatchNumber = itemDto.BatchNumber,
                    ExpiryDate = itemDto.ExpiryDate,
                    SerialNumber = itemDto.SerialNumber,
                    Notes = itemDto.Notes,
                    DeliveryId = delivery.Id,
                    SalesOrderItemId = itemDto.SalesOrderItemId,
                    MaterialId = itemDto.MaterialId
                };
                await _unitOfWork.Repository<DeliveryItem>().AddAsync(item);
            }

            await _unitOfWork.Repository<Delivery>().AddAsync(delivery);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<DeliveryDto>(delivery);
        }

        public async Task<DeliveryDto?> UpdateDeliveryAsync(Guid id, UpdateDeliveryDto updateDto)
        {
            var delivery = await _unitOfWork.Repository<Delivery>().GetByIdAsync(id);
            if (delivery == null) return null;

            delivery.ActualArrivalDate = updateDto.ActualArrivalDate;
            delivery.TrackingNumber = updateDto.TrackingNumber;
            delivery.Carrier = updateDto.Carrier;
            delivery.Notes = updateDto.Notes;
            delivery.DeliveryNotes = updateDto.DeliveryNotes;
            delivery.Status = updateDto.Status;
            delivery.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Delivery>().UpdateAsync(delivery);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<DeliveryDto>(delivery);
        }

        public async Task<bool> DeleteDeliveryAsync(Guid id)
        {
            var delivery = await _unitOfWork.Repository<Delivery>().GetByIdAsync(id);
            if (delivery == null) return false;

            await _unitOfWork.Repository<Delivery>().DeleteAsync(delivery);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<DeliveryDto?> ShipAsync(Guid id, Guid shippedById)
        {
            var delivery = await _unitOfWork.Repository<Delivery>().GetByIdAsync(id);
            if (delivery == null || delivery.Status != "Draft") return null;

            delivery.Status = "Shipped";
            delivery.ShippedDate = DateTime.UtcNow;
            delivery.ShippedById = shippedById;
            await _unitOfWork.Repository<Delivery>().UpdateAsync(delivery);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<DeliveryDto>(delivery);
        }

        public async Task<DeliveryDto?> DeliverAsync(Guid id, Guid deliveredById)
        {
            var delivery = await _unitOfWork.Repository<Delivery>().GetByIdAsync(id);
            if (delivery == null || delivery.Status != "Shipped") return null;

            delivery.Status = "Delivered";
            delivery.ActualArrivalDate = DateTime.UtcNow;
            delivery.DeliveredById = deliveredById;
            await _unitOfWork.Repository<Delivery>().UpdateAsync(delivery);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<DeliveryDto>(delivery);
        }

        private string GenerateDeliveryNumber()
        {
            return $"DEL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
