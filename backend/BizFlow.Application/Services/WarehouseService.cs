using AutoMapper;
using BizFlow.Domain.Entities;
using BizFlow.Application.DTOs;
using BizFlow.Domain.Interfaces;
using BizFlow.Application.Interfaces;

namespace BizFlow.Application.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public WarehouseService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<WarehouseDto>> GetAllWarehousesAsync()
        {
            var warehouses = await _unitOfWork.Repository<Warehouse>().GetAllAsync();
            return _mapper.Map<IEnumerable<WarehouseDto>>(warehouses);
        }

        public async Task<WarehouseDto?> GetWarehouseByIdAsync(Guid id)
        {
            var warehouse = await _unitOfWork.Repository<Warehouse>().GetByIdAsync(id);
            return _mapper.Map<WarehouseDto>(warehouse);
        }

        public async Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseDto createDto)
        {
            var warehouse = _mapper.Map<Warehouse>(createDto);
            warehouse.Id = Guid.NewGuid();
            warehouse.CreatedAt = DateTime.UtcNow;
            warehouse.IsActive = true;

            await _unitOfWork.Repository<Warehouse>().AddAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<WarehouseDto>(warehouse);
        }

        public async Task<WarehouseDto?> UpdateWarehouseAsync(Guid id, UpdateWarehouseDto updateDto)
        {
            var warehouse = await _unitOfWork.Repository<Warehouse>().GetByIdAsync(id);
            if (warehouse == null) return null;

            _mapper.Map(updateDto, warehouse);

            await _unitOfWork.Repository<Warehouse>().UpdateAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<WarehouseDto>(warehouse);
        }

        public async Task<bool> DeleteWarehouseAsync(Guid id)
        {
            var warehouse = await _unitOfWork.Repository<Warehouse>().GetByIdAsync(id);
            if (warehouse == null) return false;

            await _unitOfWork.Repository<Warehouse>().DeleteAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActivateWarehouseAsync(Guid id)
        {
            var warehouse = await _unitOfWork.Repository<Warehouse>().GetByIdAsync(id);
            if (warehouse == null) return false;

            warehouse.IsActive = true;

            await _unitOfWork.Repository<Warehouse>().UpdateAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateWarehouseAsync(Guid id)
        {
            var warehouse = await _unitOfWork.Repository<Warehouse>().GetByIdAsync(id);
            if (warehouse == null) return false;

            warehouse.IsActive = false;

            await _unitOfWork.Repository<Warehouse>().UpdateAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<StockDto>> GetStockByWarehouseAsync(Guid warehouseId)
        {
            var stocks = await _unitOfWork.Repository<Stock>().FindAsync(s => s.WarehouseId == warehouseId);
            return _mapper.Map<IEnumerable<StockDto>>(stocks);
        }

        public async Task<IEnumerable<StockMovementDto>> GetStockMovementsAsync(Guid? warehouseId = null, Guid? materialId = null)
        {
            var movements = await _unitOfWork.Repository<StockMovement>().GetAllAsync();
            
            if (warehouseId.HasValue)
                movements = movements.Where(m => m.WarehouseId == warehouseId.Value);
            
            if (materialId.HasValue)
                movements = movements.Where(m => m.MaterialId == materialId.Value);

            return _mapper.Map<IEnumerable<StockMovementDto>>(movements);
        }

        public async Task<StockMovementDto> CreateStockMovementAsync(CreateStockMovementDto createDto, Guid userId)
        {
            var movement = _mapper.Map<StockMovement>(createDto);
            movement.Id = Guid.NewGuid();
            movement.CreatedAt = DateTime.UtcNow;
            movement.CreatedBy = userId.ToString();
            movement.MovementDate = DateTime.UtcNow;
            movement.MovementNumber = $"SM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

            // Get warehouse to set company ID
            var warehouse = await _unitOfWork.Repository<Warehouse>().GetByIdAsync(createDto.WarehouseId);
            if (warehouse != null)
            {
                movement.CompanyId = warehouse.CompanyId;
            }

            // Get current stock
            var stock = await _unitOfWork.Repository<Stock>()
                .FindAsync(s => s.WarehouseId == createDto.WarehouseId && s.MaterialId == createDto.MaterialId);
            
            var currentStock = stock.FirstOrDefault();
            if (currentStock != null)
            {
                movement.StockBefore = currentStock.Quantity;
                
                // Update stock quantity based on movement type
                if (createDto.MovementType == "IN" || createDto.MovementType == "RECEIPT")
                {
                    currentStock.Quantity += createDto.Quantity;
                    currentStock.AvailableQuantity += createDto.Quantity;
                }
                else if (createDto.MovementType == "OUT" || createDto.MovementType == "ISSUE")
                {
                    currentStock.Quantity -= createDto.Quantity;
                    currentStock.AvailableQuantity -= createDto.Quantity;
                }
                
                currentStock.LastMovementDate = DateTime.UtcNow;
                await _unitOfWork.Repository<Stock>().UpdateAsync(currentStock);
                movement.StockAfter = currentStock.Quantity;
            }
            else
            {
                // Create new stock entry
                var newStock = new Stock
                {
                    CompanyId = movement.CompanyId,
                    MaterialId = createDto.MaterialId,
                    WarehouseId = createDto.WarehouseId,
                    Quantity = createDto.MovementType == "IN" || createDto.MovementType == "RECEIPT" ? createDto.Quantity : -createDto.Quantity,
                    AvailableQuantity = createDto.MovementType == "IN" || createDto.MovementType == "RECEIPT" ? createDto.Quantity : -createDto.Quantity,
                    ReservedQuantity = 0
                };
                await _unitOfWork.Repository<Stock>().AddAsync(newStock);
                movement.StockBefore = 0;
                movement.StockAfter = newStock.Quantity;
            }

            await _unitOfWork.Repository<StockMovement>().AddAsync(movement);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<StockMovementDto>(movement);
        }
    }
}
