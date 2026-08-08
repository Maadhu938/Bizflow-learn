using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IMaterialService
    {
        Task<IEnumerable<MaterialDto>> GetAllMaterialsAsync();
        Task<MaterialDto?> GetMaterialByIdAsync(Guid id);
        Task<MaterialDto> CreateMaterialAsync(CreateMaterialDto createDto);
        Task<MaterialDto?> UpdateMaterialAsync(Guid id, UpdateMaterialDto updateDto);
        Task<bool> DeleteMaterialAsync(Guid id);
        Task<bool> ActivateMaterialAsync(Guid id);
        Task<bool> DeactivateMaterialAsync(Guid id);
    }
}
