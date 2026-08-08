using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IQuotationService
    {
        Task<IEnumerable<QuotationDto>> GetAllQuotationsAsync();
        Task<QuotationDto?> GetQuotationByIdAsync(Guid id);
        Task<QuotationDto> CreateQuotationAsync(CreateQuotationDto createDto);
        Task<QuotationDto?> UpdateQuotationAsync(Guid id, UpdateQuotationDto updateDto);
        Task<bool> DeleteQuotationAsync(Guid id);
        Task<QuotationDto?> SendToCustomerAsync(Guid id);
        Task<QuotationDto?> ConvertToSalesOrderAsync(Guid id);
    }
}
