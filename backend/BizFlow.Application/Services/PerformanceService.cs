using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class PerformanceService : IPerformanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PerformanceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PerformanceReviewDto>> GetAllPerformanceReviewsAsync()
        {
            var reviews = await _unitOfWork.Repository<PerformanceReview>().GetAllAsync();
            return _mapper.Map<IEnumerable<PerformanceReviewDto>>(reviews);
        }

        public async Task<PerformanceReviewDto?> GetPerformanceReviewByIdAsync(Guid id)
        {
            var review = await _unitOfWork.Repository<PerformanceReview>().GetByIdAsync(id);
            return _mapper.Map<PerformanceReviewDto>(review);
        }

        public async Task<IEnumerable<PerformanceReviewDto>> GetPerformanceReviewsByEmployeeAsync(Guid employeeId)
        {
            var reviews = await _unitOfWork.Repository<PerformanceReview>()
                .FindAsync(p => p.EmployeeId == employeeId);
            return _mapper.Map<IEnumerable<PerformanceReviewDto>>(reviews);
        }

        public async Task<PerformanceReviewDto> CreatePerformanceReviewAsync(CreatePerformanceReviewDto createDto)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(createDto.EmployeeId);
            if (employee == null) throw new Exception("Employee not found");

            var review = new PerformanceReview
            {
                Id = Guid.NewGuid(),
                ReviewPeriod = createDto.ReviewPeriod,
                ReviewDate = createDto.ReviewDate,
                OverallRating = createDto.OverallRating,
                Strengths = createDto.Strengths,
                AreasForImprovement = createDto.AreasForImprovement,
                Goals = createDto.Goals,
                ManagerComments = createDto.Comments,
                EmployeeId = createDto.EmployeeId,
                ReviewerId = createDto.ReviewerId,
                CompanyId = employee.CompanyId
            };

            await _unitOfWork.Repository<PerformanceReview>().AddAsync(review);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PerformanceReviewDto>(review);
        }

        public async Task<PerformanceReviewDto?> UpdatePerformanceReviewAsync(Guid id, UpdatePerformanceReviewDto updateDto)
        {
            var review = await _unitOfWork.Repository<PerformanceReview>().GetByIdAsync(id);
            if (review == null) return null;

            review.OverallRating = updateDto.OverallRating;
            review.Strengths = updateDto.Strengths;
            review.AreasForImprovement = updateDto.AreasForImprovement;
            review.Goals = updateDto.Goals;
            review.ManagerComments = updateDto.Comments;
            review.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<PerformanceReview>().UpdateAsync(review);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PerformanceReviewDto>(review);
        }

        public async Task<bool> DeletePerformanceReviewAsync(Guid id)
        {
            var review = await _unitOfWork.Repository<PerformanceReview>().GetByIdAsync(id);
            if (review == null) return false;

            await _unitOfWork.Repository<PerformanceReview>().DeleteAsync(review);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
