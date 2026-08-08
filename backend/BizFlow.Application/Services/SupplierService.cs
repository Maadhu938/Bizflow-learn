using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync()
        {
            var suppliers = await _unitOfWork.Repository<Supplier>().GetAllAsync();
            return suppliers.Select(s => MapToDto(s));
        }

        public async Task<SupplierDto?> GetSupplierByIdAsync(Guid id)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            return supplier == null ? null : MapToDto(supplier);
        }

        public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto createDto)
        {
            var supplier = new Supplier
            {
                Id = Guid.NewGuid(),
                Code = createDto.Code,
                Name = createDto.Name,
                ContactPerson = createDto.ContactPerson,
                Email = createDto.Email,
                Phone = createDto.Phone,
                Address = createDto.Address,
                City = createDto.City,
                State = createDto.State,
                Country = createDto.Country,
                PostalCode = createDto.PostalCode,
                TaxId = createDto.TaxId,
                PaymentTerms = createDto.PaymentTerms,
                LeadTimeDays = createDto.LeadTimeDays,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Supplier>().AddAsync(supplier);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(supplier);
        }

        public async Task<SupplierDto?> UpdateSupplierAsync(Guid id, UpdateSupplierDto updateDto)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            if (supplier == null) return null;

            supplier.Name = updateDto.Name;
            supplier.ContactPerson = updateDto.ContactPerson;
            supplier.Email = updateDto.Email;
            supplier.Phone = updateDto.Phone;
            supplier.Address = updateDto.Address;
            supplier.City = updateDto.City;
            supplier.State = updateDto.State;
            supplier.Country = updateDto.Country;
            supplier.PostalCode = updateDto.PostalCode;
            supplier.TaxId = updateDto.TaxId;
            supplier.PaymentTerms = updateDto.PaymentTerms;
            supplier.LeadTimeDays = updateDto.LeadTimeDays;
            supplier.IsActive = updateDto.IsActive;
            supplier.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Supplier>().UpdateAsync(supplier);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(supplier);
        }

        public async Task<bool> DeleteSupplierAsync(Guid id)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            if (supplier == null) return false;

            await _unitOfWork.Repository<Supplier>().DeleteAsync(supplier);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivateSupplierAsync(Guid id)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            if (supplier == null) return false;

            supplier.IsActive = true;
            supplier.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Repository<Supplier>().UpdateAsync(supplier);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateSupplierAsync(Guid id)
        {
            var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(id);
            if (supplier == null) return false;

            supplier.IsActive = false;
            supplier.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Repository<Supplier>().UpdateAsync(supplier);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static SupplierDto MapToDto(Supplier supplier)
        {
            return new SupplierDto
            {
                Id = supplier.Id,
                Code = supplier.Code,
                Name = supplier.Name,
                ContactPerson = supplier.ContactPerson,
                Email = supplier.Email,
                Phone = supplier.Phone,
                Address = supplier.Address,
                City = supplier.City,
                State = supplier.State,
                Country = supplier.Country,
                PostalCode = supplier.PostalCode,
                TaxId = supplier.TaxId,
                PaymentTerms = supplier.PaymentTerms,
                LeadTimeDays = supplier.LeadTimeDays ?? 0,
                IsActive = supplier.IsActive,
                MaterialCount = supplier.Materials?.Count ?? 0
            };
        }
    }
}
