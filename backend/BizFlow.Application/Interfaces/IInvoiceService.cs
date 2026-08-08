using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<IEnumerable<InvoiceDto>> GetAllInvoicesAsync();
        Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id);
        Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto createDto);
        Task<InvoiceDto?> UpdateInvoiceAsync(Guid id, UpdateInvoiceDto updateDto);
        Task<bool> DeleteInvoiceAsync(Guid id);
        Task<InvoiceDto?> SubmitAsync(Guid id);
        Task<InvoiceDto?> MarkAsPaidAsync(Guid id, decimal paidAmount);
        Task<InvoiceDto?> CancelAsync(Guid id);
    }
}
