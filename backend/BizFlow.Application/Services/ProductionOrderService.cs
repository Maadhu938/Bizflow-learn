using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class ProductionOrderService : IProductionOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductionOrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductionOrderDto>> GetAllProductionOrdersAsync()
        {
            var orders = await _unitOfWork.Repository<ProductionOrder>().GetAllAsync();
            return _mapper.Map<IEnumerable<ProductionOrderDto>>(orders);
        }

        public async Task<ProductionOrderDto?> GetProductionOrderByIdAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<ProductionOrder>().GetByIdAsync(id);
            return _mapper.Map<ProductionOrderDto>(order);
        }

        public async Task<ProductionOrderDto> CreateProductionOrderAsync(CreateProductionOrderDto createDto)
        {
            var order = new ProductionOrder
            {
                Id = Guid.NewGuid(),
                OrderNumber = GenerateOrderNumber(),
                OrderDate = DateTime.UtcNow,
                Status = "Draft",
                PlannedQuantity = createDto.PlannedQuantity,
                ProducedQuantity = 0,
                RejectedQuantity = 0,
                Notes = createDto.Notes,
                BillOfMaterialsId = createDto.BillOfMaterialsId,
                WorkCenterId = createDto.WorkCenterId,
                CompanyId = Guid.Empty,
                PlannedStartDate = createDto.PlannedStartDate,
                PlannedEndDate = createDto.PlannedEndDate
            };

            if (createDto.BillOfMaterialsId.HasValue)
            {
                var bom = await _unitOfWork.Repository<BillOfMaterials>().GetByIdAsync(createDto.BillOfMaterialsId.Value);
                if (bom != null)
                {
                    order.BillOfMaterials = bom;
                }
            }

            await _unitOfWork.Repository<ProductionOrder>().AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ProductionOrderDto>(order);
        }

        public async Task<ProductionOrderDto?> UpdateProductionOrderAsync(Guid id, UpdateProductionOrderDto updateDto)
        {
            var order = await _unitOfWork.Repository<ProductionOrder>().GetByIdAsync(id);
            if (order == null) return null;

            order.PlannedStartDate = updateDto.PlannedStartDate;
            order.PlannedEndDate = updateDto.PlannedEndDate;
            order.Notes = updateDto.Notes;
            order.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<ProductionOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ProductionOrderDto>(order);
        }

        public async Task<bool> DeleteProductionOrderAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<ProductionOrder>().GetByIdAsync(id);
            if (order == null) return false;

            await _unitOfWork.Repository<ProductionOrder>().DeleteAsync(order);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<ProductionOrderDto?> StartProductionAsync(Guid id)
        {
            var order = await _unitOfWork.Repository<ProductionOrder>().GetByIdAsync(id);
            if (order == null || order.Status != "Draft") return null;

            order.Status = "InProgress";
            order.ActualStartDate = DateTime.UtcNow;
            await _unitOfWork.Repository<ProductionOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ProductionOrderDto>(order);
        }

        public async Task<ProductionOrderDto?> CompleteProductionAsync(Guid id, int producedQuantity, int rejectedQuantity)
        {
            var order = await _unitOfWork.Repository<ProductionOrder>().GetByIdAsync(id);
            if (order == null || order.Status != "InProgress") return null;

            order.Status = "Completed";
            order.ActualEndDate = DateTime.UtcNow;
            order.ProducedQuantity = producedQuantity;
            order.RejectedQuantity = rejectedQuantity;
            await _unitOfWork.Repository<ProductionOrder>().UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ProductionOrderDto>(order);
        }

        private string GenerateOrderNumber()
        {
            return $"MFG-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
