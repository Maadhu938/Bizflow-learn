using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IPerformanceService
    {
        Task<IEnumerable<PerformanceReviewDto>> GetAllPerformanceReviewsAsync();
        Task<PerformanceReviewDto?> GetPerformanceReviewByIdAsync(Guid id);
        Task<IEnumerable<PerformanceReviewDto>> GetPerformanceReviewsByEmployeeAsync(Guid employeeId);
        Task<PerformanceReviewDto> CreatePerformanceReviewAsync(CreatePerformanceReviewDto createDto);
        Task<PerformanceReviewDto?> UpdatePerformanceReviewAsync(Guid id, UpdatePerformanceReviewDto updateDto);
        Task<bool> DeletePerformanceReviewAsync(Guid id);
    }
}
