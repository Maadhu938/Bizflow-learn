using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface ISalesOrderService
    {
        Task<IEnumerable<SalesOrderDto>> GetAllSalesOrdersAsync();
        Task<SalesOrderDto?> GetSalesOrderByIdAsync(Guid id);
        Task<SalesOrderDto> CreateSalesOrderAsync(CreateSalesOrderDto createDto);
        Task<SalesOrderDto?> UpdateSalesOrderAsync(Guid id, UpdateSalesOrderDto updateDto);
        Task<bool> DeleteSalesOrderAsync(Guid id);
        Task<SalesOrderDto?> ConfirmAsync(Guid id);
        Task<SalesOrderDto?> CancelAsync(Guid id);
    }
}
