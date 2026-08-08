using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
        Task<EmployeeDto?> GetEmployeeByIdAsync(Guid id);
        Task<EmployeeDto?> GetEmployeeByUserIdAsync(Guid userId);
        Task<IEnumerable<EmployeeDto>> GetEmployeesByCompanyAsync(Guid companyId);
        Task<IEnumerable<EmployeeDto>> GetEmployeesByDepartmentAsync(Guid departmentId);
        Task<IEnumerable<EmployeeDto>> GetEmployeesByManagerAsync(Guid managerId);
        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createDto);
        Task<EmployeeDto?> UpdateEmployeeAsync(Guid id, UpdateEmployeeDto updateDto);
        Task<bool> DeleteEmployeeAsync(Guid id);
        Task<bool> TerminateEmployeeAsync(Guid id, DateTime terminationDate);
    }
}
