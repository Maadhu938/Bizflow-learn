using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CompanyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
        {
            var companies = await _unitOfWork.Repository<Company>().GetAllAsync();
            return companies.Select(c => MapToDto(c));
        }

        public async Task<CompanyDto?> GetCompanyByIdAsync(Guid id)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(id);
            return company == null ? null : MapToDto(company);
        }

        public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createDto)
        {
            var company = new Company
            {
                Id = Guid.NewGuid(),
                Name = createDto.Name,
                LegalName = createDto.LegalName,
                TaxId = createDto.TaxId,
                RegistrationNumber = createDto.RegistrationNumber,
                Address = createDto.Address,
                City = createDto.City,
                State = createDto.State,
                Country = createDto.Country,
                PostalCode = createDto.PostalCode,
                Phone = createDto.Phone,
                Email = createDto.Email,
                Website = createDto.Website,
                Currency = createDto.Currency ?? "USD",
                TimeZone = createDto.TimeZone ?? "UTC",
                IsActive = true
            };

            await _unitOfWork.Repository<Company>().AddAsync(company);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(company);
        }

        public async Task<CompanyDto?> UpdateCompanyAsync(Guid id, UpdateCompanyDto updateDto)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(id);
            if (company == null) return null;

            company.Name = updateDto.Name;
            company.LegalName = updateDto.LegalName;
            company.TaxId = updateDto.TaxId;
            company.RegistrationNumber = updateDto.RegistrationNumber;
            company.Address = updateDto.Address;
            company.City = updateDto.City;
            company.State = updateDto.State;
            company.Country = updateDto.Country;
            company.PostalCode = updateDto.PostalCode;
            company.Phone = updateDto.Phone;
            company.Email = updateDto.Email;
            company.Website = updateDto.Website;
            company.LogoUrl = updateDto.LogoUrl;
            company.Currency = updateDto.Currency;
            company.TimeZone = updateDto.TimeZone;
            company.IsActive = updateDto.IsActive;

            await _unitOfWork.Repository<Company>().UpdateAsync(company);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(company);
        }

        public async Task<bool> DeleteCompanyAsync(Guid id)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(id);
            if (company == null) return false;

            await _unitOfWork.Repository<Company>().DeleteAsync(company);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivateCompanyAsync(Guid id)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(id);
            if (company == null) return false;

            company.IsActive = true;
            await _unitOfWork.Repository<Company>().UpdateAsync(company);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateCompanyAsync(Guid id)
        {
            var company = await _unitOfWork.Repository<Company>().GetByIdAsync(id);
            if (company == null) return false;

            company.IsActive = false;
            await _unitOfWork.Repository<Company>().UpdateAsync(company);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static CompanyDto MapToDto(Company company)
        {
            return new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                LegalName = company.LegalName,
                TaxId = company.TaxId,
                RegistrationNumber = company.RegistrationNumber,
                Address = company.Address,
                City = company.City,
                State = company.State,
                Country = company.Country,
                PostalCode = company.PostalCode,
                Phone = company.Phone,
                Email = company.Email,
                Website = company.Website,
                LogoUrl = company.LogoUrl,
                Currency = company.Currency,
                TimeZone = company.TimeZone,
                IsActive = company.IsActive,
                BranchCount = company.Branches?.Count ?? 0,
                EmployeeCount = company.Employees?.Count ?? 0
            };
        }
    }
}
