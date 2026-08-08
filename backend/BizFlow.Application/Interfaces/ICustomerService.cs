using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
        Task<CustomerDto?> GetCustomerByIdAsync(Guid id);
        Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto createDto);
        Task<CustomerDto?> UpdateCustomerAsync(Guid id, UpdateCustomerDto updateDto);
        Task<bool> DeleteCustomerAsync(Guid id);
        Task<bool> ActivateCustomerAsync(Guid id);
        Task<bool> DeactivateCustomerAsync(Guid id);
    }
}
