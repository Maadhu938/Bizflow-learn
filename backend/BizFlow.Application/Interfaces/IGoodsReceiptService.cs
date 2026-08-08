using BizFlow.Application.DTOs;

namespace BizFlow.Application.Interfaces
{
    public interface IGoodsReceiptService
    {
        Task<IEnumerable<GoodsReceiptDto>> GetAllGoodsReceiptsAsync();
        Task<GoodsReceiptDto?> GetGoodsReceiptByIdAsync(Guid id);
        Task<GoodsReceiptDto> CreateGoodsReceiptAsync(CreateGoodsReceiptDto createDto, Guid userId);
        Task<GoodsReceiptDto?> UpdateGoodsReceiptAsync(Guid id, UpdateGoodsReceiptDto updateDto);
        Task<bool> DeleteGoodsReceiptAsync(Guid id);
        Task<GoodsReceiptDto?> SubmitForVerificationAsync(Guid id);
        Task<GoodsReceiptDto?> VerifyAsync(Guid id, Guid verifiedById);
    }
}
