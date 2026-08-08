using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IProductionOrderService
    {
        Task<IEnumerable<ProductionOrderDto>> GetAllProductionOrdersAsync();
        Task<ProductionOrderDto?> GetProductionOrderByIdAsync(Guid id);
        Task<ProductionOrderDto> CreateProductionOrderAsync(CreateProductionOrderDto createDto);
        Task<ProductionOrderDto?> UpdateProductionOrderAsync(Guid id, UpdateProductionOrderDto updateDto);
        Task<bool> DeleteProductionOrderAsync(Guid id);
        Task<ProductionOrderDto?> StartProductionAsync(Guid id);
        Task<ProductionOrderDto?> CompleteProductionAsync(Guid id, int producedQuantity, int rejectedQuantity);
    }
}
