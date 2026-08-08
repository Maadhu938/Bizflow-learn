using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AttendanceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AttendanceDto>> GetAllAttendanceAsync()
        {
            var attendance = await _unitOfWork.Repository<Attendance>().GetAllAsync();
            return _mapper.Map<IEnumerable<AttendanceDto>>(attendance);
        }

        public async Task<AttendanceDto?> GetAttendanceByIdAsync(Guid id)
        {
            var attendance = await _unitOfWork.Repository<Attendance>().GetByIdAsync(id);
            return _mapper.Map<AttendanceDto>(attendance);
        }

        public async Task<IEnumerable<AttendanceDto>> GetAttendanceByEmployeeAsync(Guid employeeId)
        {
            var attendance = await _unitOfWork.Repository<Attendance>()
                .FindAsync(a => a.EmployeeId == employeeId);
            return _mapper.Map<IEnumerable<AttendanceDto>>(attendance);
        }

        public async Task<IEnumerable<AttendanceDto>> GetAttendanceByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var attendance = await _unitOfWork.Repository<Attendance>()
                .FindAsync(a => a.Date >= startDate && a.Date <= endDate);
            return _mapper.Map<IEnumerable<AttendanceDto>>(attendance);
        }

        public async Task<AttendanceDto> CreateAttendanceAsync(CreateAttendanceDto createDto)
        {
            var attendance = new Attendance
            {
                Id = Guid.NewGuid(),
                Date = createDto.Date.Date,
                CheckIn = createDto.CheckIn,
                CheckOut = createDto.CheckOut,
                Status = createDto.Status,
                Notes = createDto.Notes,
                EmployeeId = createDto.EmployeeId,
                CompanyId = Guid.Empty
            };

            await _unitOfWork.Repository<Attendance>().AddAsync(attendance);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<AttendanceDto>(attendance);
        }

        public async Task<AttendanceDto?> UpdateAttendanceAsync(Guid id, UpdateAttendanceDto updateDto)
        {
            var attendance = await _unitOfWork.Repository<Attendance>().GetByIdAsync(id);
            if (attendance == null) return null;

            attendance.CheckIn = updateDto.CheckIn;
            attendance.CheckOut = updateDto.CheckOut;
            attendance.Status = updateDto.Status;
            attendance.Notes = updateDto.Notes;
            attendance.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Attendance>().UpdateAsync(attendance);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<AttendanceDto>(attendance);
        }

        public async Task<bool> DeleteAttendanceAsync(Guid id)
        {
            var attendance = await _unitOfWork.Repository<Attendance>().GetByIdAsync(id);
            if (attendance == null) return false;

            await _unitOfWork.Repository<Attendance>().DeleteAsync(attendance);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
