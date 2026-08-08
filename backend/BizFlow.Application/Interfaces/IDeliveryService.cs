using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IDeliveryService
    {
        Task<IEnumerable<DeliveryDto>> GetAllDeliveriesAsync();
        Task<DeliveryDto?> GetDeliveryByIdAsync(Guid id);
        Task<DeliveryDto> CreateDeliveryAsync(CreateDeliveryDto createDto);
        Task<DeliveryDto?> UpdateDeliveryAsync(Guid id, UpdateDeliveryDto updateDto);
        Task<bool> DeleteDeliveryAsync(Guid id);
        Task<DeliveryDto?> ShipAsync(Guid id, Guid shippedById);
        Task<DeliveryDto?> DeliverAsync(Guid id, Guid deliveredById);
    }
}
