using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IPayrollService
    {
        Task<IEnumerable<PayrollDto>> GetAllPayrollsAsync();
        Task<PayrollDto?> GetPayrollByIdAsync(Guid id);
        Task<IEnumerable<PayrollDto>> GetPayrollByEmployeeAsync(Guid employeeId);
        Task<PayrollDto> CreatePayrollAsync(CreatePayrollDto createDto);
        Task<PayrollDto?> UpdatePayrollAsync(Guid id, UpdatePayrollDto updateDto);
        Task<bool> DeletePayrollAsync(Guid id);
        Task<PayrollDto?> ProcessPayrollAsync(Guid id);
    }
}
