using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface ILeaveService
    {
        Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequestsAsync();
        Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(Guid id);
        Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByEmployeeAsync(Guid employeeId);
        Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestDto createDto);
        Task<LeaveRequestDto?> ApproveLeaveRequestAsync(Guid id, ApproveLeaveRequestDto approveDto, Guid approvedById);
        Task<LeaveRequestDto?> RejectLeaveRequestAsync(Guid id, string reason, Guid rejectedById);
        Task<bool> DeleteLeaveRequestAsync(Guid id);
    }
}
