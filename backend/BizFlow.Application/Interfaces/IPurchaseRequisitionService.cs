using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IPurchaseRequisitionService
    {
        Task<IEnumerable<PurchaseRequisitionDto>> GetAllPurchaseRequisitionsAsync();
        Task<PurchaseRequisitionDto?> GetPurchaseRequisitionByIdAsync(Guid id);
        Task<PurchaseRequisitionDto> CreatePurchaseRequisitionAsync(CreatePurchaseRequisitionDto createDto, Guid userId);
        Task<PurchaseRequisitionDto?> UpdatePurchaseRequisitionAsync(Guid id, UpdatePurchaseRequisitionDto updateDto);
        Task<bool> DeletePurchaseRequisitionAsync(Guid id);
        Task<PurchaseRequisitionDto?> SubmitAsync(Guid id);
        Task<PurchaseRequisitionDto?> ApproveAsync(Guid id, Guid approvedById);
        Task<PurchaseRequisitionDto?> RejectAsync(Guid id, string reason);
    }
}
