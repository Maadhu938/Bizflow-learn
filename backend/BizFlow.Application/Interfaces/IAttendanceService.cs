using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IAttendanceService
    {
        Task<IEnumerable<AttendanceDto>> GetAllAttendanceAsync();
        Task<AttendanceDto?> GetAttendanceByIdAsync(Guid id);
        Task<IEnumerable<AttendanceDto>> GetAttendanceByEmployeeAsync(Guid employeeId);
        Task<IEnumerable<AttendanceDto>> GetAttendanceByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<AttendanceDto> CreateAttendanceAsync(CreateAttendanceDto createDto);
        Task<AttendanceDto?> UpdateAttendanceAsync(Guid id, UpdateAttendanceDto updateDto);
        Task<bool> DeleteAttendanceAsync(Guid id);
    }
}
