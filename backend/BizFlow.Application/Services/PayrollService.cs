using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class PayrollService : IPayrollService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PayrollService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PayrollDto>> GetAllPayrollsAsync()
        {
            var records = await _unitOfWork.Repository<Payroll>().GetAllAsync();
            return _mapper.Map<IEnumerable<PayrollDto>>(records);
        }

        public async Task<PayrollDto?> GetPayrollByIdAsync(Guid id)
        {
            var record = await _unitOfWork.Repository<Payroll>().GetByIdAsync(id);
            return _mapper.Map<PayrollDto>(record);
        }

        public async Task<IEnumerable<PayrollDto>> GetPayrollByEmployeeAsync(Guid employeeId)
        {
            var records = await _unitOfWork.Repository<Payroll>()
                .FindAsync(p => p.EmployeeId == employeeId);
            return _mapper.Map<IEnumerable<PayrollDto>>(records);
        }

        public async Task<PayrollDto> CreatePayrollAsync(CreatePayrollDto createDto)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(createDto.EmployeeId);
            if (employee == null) throw new Exception("Employee not found");

            var now = DateTime.UtcNow;
            var record = new Payroll
            {
                Id = Guid.NewGuid(),
                PayrollNumber = $"PAY-{now:yyyyMM}-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}",
                Year = now.Year,
                Month = now.Month,
                PayDate = createDto.PayDate,
                PeriodStart = new DateTime(now.Year, now.Month, 1),
                PeriodEnd = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month)),
                Status = "Draft",
                BasicSalary = createDto.BasicSalary,
                Allowances = createDto.Allowances,
                Tax = createDto.TaxAmount,
                TotalDeductions = createDto.Deductions,
                NetSalary = createDto.BasicSalary + createDto.Allowances - createDto.Deductions - createDto.TaxAmount,
                IsPaid = false,
                EmployeeId = createDto.EmployeeId,
                CompanyId = employee.CompanyId
            };

            await _unitOfWork.Repository<Payroll>().AddAsync(record);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PayrollDto>(record);
        }

        public async Task<PayrollDto?> UpdatePayrollAsync(Guid id, UpdatePayrollDto updateDto)
        {
            var record = await _unitOfWork.Repository<Payroll>().GetByIdAsync(id);
            if (record == null) return null;

            record.BasicSalary = updateDto.BasicSalary;
            record.Allowances = updateDto.Allowances;
            record.Tax = updateDto.TaxAmount;
            record.TotalDeductions = updateDto.Deductions;
            record.NetSalary = updateDto.NetSalary;
            record.Status = updateDto.Status;
            record.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Payroll>().UpdateAsync(record);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PayrollDto>(record);
        }

        public async Task<bool> DeletePayrollAsync(Guid id)
        {
            var record = await _unitOfWork.Repository<Payroll>().GetByIdAsync(id);
            if (record == null) return false;

            await _unitOfWork.Repository<Payroll>().DeleteAsync(record);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PayrollDto?> ProcessPayrollAsync(Guid id)
        {
            var record = await _unitOfWork.Repository<Payroll>().GetByIdAsync(id);
            if (record == null) return null;

            record.IsPaid = true;
            record.PaidAt = DateTime.UtcNow;
            record.Status = "Paid";
            await _unitOfWork.Repository<Payroll>().UpdateAsync(record);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PayrollDto>(record);
        }
    }
}
