using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _unitOfWork.Repository<Employee>().GetAllAsync();
            return employees.Select(e => MapToDto(e));
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(Guid id)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(id);
            return employee == null ? null : MapToDto(employee);
        }

        public async Task<EmployeeDto?> GetEmployeeByUserIdAsync(Guid userId)
        {
            var employees = await _unitOfWork.Repository<Employee>().FindAsync(e => e.User != null && e.User.Id == userId);
            var employee = employees.FirstOrDefault();
            return employee == null ? null : MapToDto(employee);
        }

        public async Task<IEnumerable<EmployeeDto>> GetEmployeesByCompanyAsync(Guid companyId)
        {
            var employees = await _unitOfWork.Repository<Employee>().FindAsync(e => e.CompanyId == companyId);
            return employees.Select(e => MapToDto(e));
        }

        public async Task<IEnumerable<EmployeeDto>> GetEmployeesByDepartmentAsync(Guid departmentId)
        {
            var employees = await _unitOfWork.Repository<Employee>().FindAsync(e => e.DepartmentId == departmentId);
            return employees.Select(e => MapToDto(e));
        }

        public async Task<IEnumerable<EmployeeDto>> GetEmployeesByManagerAsync(Guid managerId)
        {
            var employees = await _unitOfWork.Repository<Employee>().FindAsync(e => e.ManagerId == managerId);
            return employees.Select(e => MapToDto(e));
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createDto)
        {
            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                EmployeeCode = createDto.EmployeeCode,
                FirstName = createDto.FirstName,
                LastName = createDto.LastName,
                Email = createDto.Email,
                Phone = createDto.Phone,
                DateOfBirth = createDto.DateOfBirth,
                JoinDate = createDto.HireDate,
                Gender = createDto.Gender,
                Address = createDto.Address,
                EmergencyContactName = createDto.EmergencyContact,
                EmergencyContactPhone = createDto.EmergencyPhone,
                BaseSalary = createDto.Salary,
                EmploymentType = createDto.EmploymentType,
                Status = "Active",
                CompanyId = createDto.CompanyId,
                BranchId = createDto.BranchId,
                DepartmentId = createDto.DepartmentId,
                DesignationId = createDto.DesignationId,
                ManagerId = createDto.ManagerId
            };

            await _unitOfWork.Repository<Employee>().AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(employee);
        }

        public async Task<EmployeeDto?> UpdateEmployeeAsync(Guid id, UpdateEmployeeDto updateDto)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(id);
            if (employee == null) return null;

            employee.FirstName = updateDto.FirstName;
            employee.LastName = updateDto.LastName;
            employee.Email = updateDto.Email;
            employee.Phone = updateDto.Phone;
            employee.DateOfBirth = updateDto.DateOfBirth;
            employee.Gender = updateDto.Gender;
            employee.Address = updateDto.Address;
            employee.EmergencyContactName = updateDto.EmergencyContact;
            employee.EmergencyContactPhone = updateDto.EmergencyPhone;
            employee.BaseSalary = updateDto.Salary;
            employee.EmploymentType = updateDto.EmploymentType;
            employee.Status = updateDto.Status;
            employee.BranchId = updateDto.BranchId;
            employee.DepartmentId = updateDto.DepartmentId;
            employee.DesignationId = updateDto.DesignationId;
            employee.ManagerId = updateDto.ManagerId;

            await _unitOfWork.Repository<Employee>().UpdateAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(employee);
        }

        public async Task<bool> DeleteEmployeeAsync(Guid id)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(id);
            if (employee == null) return false;

            await _unitOfWork.Repository<Employee>().DeleteAsync(employee);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TerminateEmployeeAsync(Guid id, DateTime terminationDate)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(id);
            if (employee == null) return false;

            employee.Status = "Terminated";
            employee.TerminationDate = terminationDate;

            await _unitOfWork.Repository<Employee>().UpdateAsync(employee);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                DateOfBirth = employee.DateOfBirth,
                HireDate = employee.JoinDate,
                TerminationDate = employee.TerminationDate,
                Gender = employee.Gender,
                Address = employee.Address,
                EmergencyContact = employee.EmergencyContactName,
                EmergencyPhone = employee.EmergencyContactPhone,
                Salary = employee.BaseSalary,
                EmploymentType = employee.EmploymentType ?? "FullTime",
                Status = employee.Status ?? "Active",
                UserEmail = employee.User?.Email,
                CompanyId = employee.CompanyId,
                CompanyName = employee.Company?.Name ?? string.Empty,
                BranchId = employee.BranchId,
                BranchName = employee.Branch?.Name,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department?.Name,
                DesignationId = employee.DesignationId,
                DesignationTitle = employee.Designation?.Name,
                ManagerId = employee.ManagerId,
                ManagerName = employee.Manager != null ? $"{employee.Manager.FirstName} {employee.Manager.LastName}" : null
            };
        }
    }
}
