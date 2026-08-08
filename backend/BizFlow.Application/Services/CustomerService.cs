using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
        {
            var customers = await _unitOfWork.Repository<Customer>().GetAllAsync();
            return customers.Select(c => MapToDto(c));
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(Guid id)
        {
            var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(id);
            return customer == null ? null : MapToDto(customer);
        }

        public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto createDto)
        {
            var customer = new Customer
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
                CreditLimit = createDto.CreditLimit,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Customer>().AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<CustomerDto?> UpdateCustomerAsync(Guid id, UpdateCustomerDto updateDto)
        {
            var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(id);
            if (customer == null) return null;

            customer.Name = updateDto.Name;
            customer.ContactPerson = updateDto.ContactPerson;
            customer.Email = updateDto.Email;
            customer.Phone = updateDto.Phone;
            customer.Address = updateDto.Address;
            customer.City = updateDto.City;
            customer.State = updateDto.State;
            customer.Country = updateDto.Country;
            customer.PostalCode = updateDto.PostalCode;
            customer.TaxId = updateDto.TaxId;
            customer.PaymentTerms = updateDto.PaymentTerms;
            customer.CreditLimit = updateDto.CreditLimit;
            customer.IsActive = updateDto.IsActive;
            customer.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Customer>().UpdateAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<bool> DeleteCustomerAsync(Guid id)
        {
            var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(id);
            if (customer == null) return false;

            await _unitOfWork.Repository<Customer>().DeleteAsync(customer);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivateCustomerAsync(Guid id)
        {
            var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(id);
            if (customer == null) return false;

            customer.IsActive = true;
            customer.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Repository<Customer>().UpdateAsync(customer);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateCustomerAsync(Guid id)
        {
            var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(id);
            if (customer == null) return false;

            customer.IsActive = false;
            customer.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Repository<Customer>().UpdateAsync(customer);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static CustomerDto MapToDto(Customer customer)
        {
            return new CustomerDto
            {
                Id = customer.Id,
                Code = customer.Code,
                Name = customer.Name,
                ContactPerson = customer.ContactPerson,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
                City = customer.City,
                State = customer.State,
                Country = customer.Country,
                PostalCode = customer.PostalCode,
                TaxId = customer.TaxId,
                PaymentTerms = customer.PaymentTerms,
                CreditLimit = customer.CreditLimit ?? 0,
                IsActive = customer.IsActive
            };
        }
    }
}
