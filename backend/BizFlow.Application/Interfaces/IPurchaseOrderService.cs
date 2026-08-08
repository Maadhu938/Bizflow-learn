using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IPurchaseOrderService
    {
        Task<IEnumerable<PurchaseOrderDto>> GetAllPurchaseOrdersAsync();
        Task<PurchaseOrderDto?> GetPurchaseOrderByIdAsync(Guid id);
        Task<PurchaseOrderDto> CreatePurchaseOrderAsync(CreatePurchaseOrderDto createDto);
        Task<PurchaseOrderDto?> UpdatePurchaseOrderAsync(Guid id, UpdatePurchaseOrderDto updateDto);
        Task<bool> DeletePurchaseOrderAsync(Guid id);
        Task<PurchaseOrderDto?> SubmitForApprovalAsync(Guid id);
        Task<PurchaseOrderDto?> ApproveAsync(Guid id, Guid approvedById);
        Task<PurchaseOrderDto?> RejectAsync(Guid id, string reason);
    }
}
