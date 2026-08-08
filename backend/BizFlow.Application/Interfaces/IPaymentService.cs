using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync();
        Task<PaymentDto?> GetPaymentByIdAsync(Guid id);
        Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto createDto, Guid userId);
        Task<PaymentDto?> UpdatePaymentAsync(Guid id, UpdatePaymentDto updateDto);
        Task<bool> DeletePaymentAsync(Guid id);
        Task<PaymentDto?> ProcessPaymentAsync(Guid id);
    }
}
