using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LeaveService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequestsAsync()
        {
            var requests = await _unitOfWork.Repository<LeaveRequest>().GetAllAsync();
            return _mapper.Map<IEnumerable<LeaveRequestDto>>(requests);
        }

        public async Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(Guid id)
        {
            var request = await _unitOfWork.Repository<LeaveRequest>().GetByIdAsync(id);
            return _mapper.Map<LeaveRequestDto>(request);
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetLeaveRequestsByEmployeeAsync(Guid employeeId)
        {
            var requests = await _unitOfWork.Repository<LeaveRequest>()
                .FindAsync(l => l.EmployeeId == employeeId);
            return _mapper.Map<IEnumerable<LeaveRequestDto>>(requests);
        }

        public async Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestDto createDto)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(createDto.EmployeeId);
            if (employee == null) throw new Exception("Employee not found");

            var request = new LeaveRequest
            {
                Id = Guid.NewGuid(),
                LeaveType = createDto.LeaveType,
                StartDate = createDto.StartDate,
                EndDate = createDto.EndDate,
                TotalDays = (createDto.EndDate - createDto.StartDate).Days + 1,
                Status = "Pending",
                Reason = createDto.Reason,
                Notes = createDto.Reason,
                EmployeeId = createDto.EmployeeId,
                CompanyId = employee.CompanyId
            };

            await _unitOfWork.Repository<LeaveRequest>().AddAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<LeaveRequestDto>(request);
        }

        public async Task<LeaveRequestDto?> ApproveLeaveRequestAsync(Guid id, ApproveLeaveRequestDto approveDto, Guid approvedById)
        {
            var request = await _unitOfWork.Repository<LeaveRequest>().GetByIdAsync(id);
            if (request == null || request.Status != "Pending") return null;

            request.Status = "Approved";
            request.Notes = approveDto.Comments;
            request.ApprovedAt = DateTime.UtcNow;
            request.ApprovedById = approvedById;
            await _unitOfWork.Repository<LeaveRequest>().UpdateAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<LeaveRequestDto>(request);
        }

        public async Task<LeaveRequestDto?> RejectLeaveRequestAsync(Guid id, string reason, Guid rejectedById)
        {
            var request = await _unitOfWork.Repository<LeaveRequest>().GetByIdAsync(id);
            if (request == null || request.Status != "Pending") return null;

            request.Status = "Rejected";
            request.RejectionReason = reason;
            request.Notes = reason;
            request.ApprovedAt = DateTime.UtcNow;
            request.ApprovedById = rejectedById;
            await _unitOfWork.Repository<LeaveRequest>().UpdateAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<LeaveRequestDto>(request);
        }

        public async Task<bool> DeleteLeaveRequestAsync(Guid id)
        {
            var request = await _unitOfWork.Repository<LeaveRequest>().GetByIdAsync(id);
            if (request == null) return false;

            await _unitOfWork.Repository<LeaveRequest>().DeleteAsync(request);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
