using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface ICompanyService
    {
        Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
        Task<CompanyDto?> GetCompanyByIdAsync(Guid id);
        Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createDto);
        Task<CompanyDto?> UpdateCompanyAsync(Guid id, UpdateCompanyDto updateDto);
        Task<bool> DeleteCompanyAsync(Guid id);
        Task<bool> ActivateCompanyAsync(Guid id);
        Task<bool> DeactivateCompanyAsync(Guid id);
    }
}
