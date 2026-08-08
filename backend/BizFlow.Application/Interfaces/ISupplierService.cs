using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync();
        Task<SupplierDto?> GetSupplierByIdAsync(Guid id);
        Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto createDto);
        Task<SupplierDto?> UpdateSupplierAsync(Guid id, UpdateSupplierDto updateDto);
        Task<bool> DeleteSupplierAsync(Guid id);
        Task<bool> ActivateSupplierAsync(Guid id);
        Task<bool> DeactivateSupplierAsync(Guid id);
    }
}
