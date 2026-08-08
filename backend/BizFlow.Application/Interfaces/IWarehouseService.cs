using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IWarehouseService
    {
        Task<IEnumerable<WarehouseDto>> GetAllWarehousesAsync();
        Task<WarehouseDto?> GetWarehouseByIdAsync(Guid id);
        Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseDto createDto);
        Task<WarehouseDto?> UpdateWarehouseAsync(Guid id, UpdateWarehouseDto updateDto);
        Task<bool> DeleteWarehouseAsync(Guid id);
        Task<bool> ActivateWarehouseAsync(Guid id);
        Task<bool> DeactivateWarehouseAsync(Guid id);
        Task<IEnumerable<StockDto>> GetStockByWarehouseAsync(Guid warehouseId);
        Task<IEnumerable<StockMovementDto>> GetStockMovementsAsync(Guid? warehouseId = null, Guid? materialId = null);
        Task<StockMovementDto> CreateStockMovementAsync(CreateStockMovementDto createDto, Guid userId);
    }
}
