using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class GoodsReceiptService : IGoodsReceiptService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GoodsReceiptService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GoodsReceiptDto>> GetAllGoodsReceiptsAsync()
        {
            var receipts = await _unitOfWork.Repository<GoodsReceipt>().GetAllAsync();
            return _mapper.Map<IEnumerable<GoodsReceiptDto>>(receipts);
        }

        public async Task<GoodsReceiptDto?> GetGoodsReceiptByIdAsync(Guid id)
        {
            var receipt = await _unitOfWork.Repository<GoodsReceipt>().GetByIdAsync(id);
            return _mapper.Map<GoodsReceiptDto>(receipt);
        }

        public async Task<GoodsReceiptDto> CreateGoodsReceiptAsync(CreateGoodsReceiptDto createDto, Guid userId)
        {
            var purchaseOrder = await _unitOfWork.Repository<PurchaseOrder>().GetByIdAsync(createDto.PurchaseOrderId);
            if (purchaseOrder == null) throw new Exception("Purchase Order not found");

            var receipt = new GoodsReceipt
            {
                Id = Guid.NewGuid(),
                ReceiptNumber = GenerateReceiptNumber(),
                ReceiptDate = DateTime.UtcNow,
                Status = "Draft",
                PurchaseOrderId = createDto.PurchaseOrderId,
                SupplierId = purchaseOrder.SupplierId,
                WarehouseId = createDto.WarehouseId,
                ReceivedById = userId,
                SupplierDeliveryNote = createDto.SupplierDeliveryNote,
                Notes = createDto.Notes,
                CompanyId = Guid.Empty,
                TotalItems = createDto.Items.Count,
                TotalQuantity = createDto.Items.Sum(i => i.ReceivedQuantity),
                TotalAmount = 0
            };

            decimal totalAmount = 0;
            foreach (var itemDto in createDto.Items)
            {
                var poItem = await _unitOfWork.Repository<PurchaseOrderItem>().GetByIdAsync(itemDto.PurchaseOrderItemId);
                if (poItem == null) throw new Exception($"Purchase Order Item {itemDto.PurchaseOrderItemId} not found");

                var receiptItem = new GoodsReceiptItem
                {
                    Id = Guid.NewGuid(),
                    LineNumber = itemDto.LineNumber,
                    OrderedQuantity = poItem.Quantity,
                    ReceivedQuantity = itemDto.ReceivedQuantity,
                    AcceptedQuantity = itemDto.AcceptedQuantity,
                    RejectedQuantity = itemDto.RejectedQuantity,
                    UnitOfMeasure = itemDto.UnitOfMeasure,
                    UnitPrice = poItem.UnitPrice,
                    LineTotal = itemDto.AcceptedQuantity * poItem.UnitPrice,
                    BatchNumber = itemDto.BatchNumber,
                    ExpiryDate = itemDto.ExpiryDate,
                    SerialNumber = itemDto.SerialNumber,
                    Notes = itemDto.Notes,
                    QualityCheckRequired = itemDto.QualityCheckRequired,
                    QualityCheckPassed = !itemDto.QualityCheckRequired,
                    GoodsReceiptId = receipt.Id,
                    PurchaseOrderItemId = itemDto.PurchaseOrderItemId,
                    MaterialId = itemDto.MaterialId
                };

                totalAmount += receiptItem.LineTotal;
                poItem.ReceivedQuantity += itemDto.ReceivedQuantity;
                await _unitOfWork.Repository<PurchaseOrderItem>().UpdateAsync(poItem);
                await _unitOfWork.Repository<GoodsReceiptItem>().AddAsync(receiptItem);
            }

            receipt.TotalAmount = totalAmount;
            await _unitOfWork.Repository<GoodsReceipt>().AddAsync(receipt);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<GoodsReceiptDto>(receipt);
        }

        public async Task<GoodsReceiptDto?> UpdateGoodsReceiptAsync(Guid id, UpdateGoodsReceiptDto updateDto)
        {
            var receipt = await _unitOfWork.Repository<GoodsReceipt>().GetByIdAsync(id);
            if (receipt == null) return null;

            receipt.Notes = updateDto.Notes;
            receipt.QualityCheckPassed = updateDto.QualityCheckPassed;
            receipt.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<GoodsReceipt>().UpdateAsync(receipt);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<GoodsReceiptDto>(receipt);
        }

        public async Task<bool> DeleteGoodsReceiptAsync(Guid id)
        {
            var receipt = await _unitOfWork.Repository<GoodsReceipt>().GetByIdAsync(id);
            if (receipt == null) return false;

            await _unitOfWork.Repository<GoodsReceipt>().DeleteAsync(receipt);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<GoodsReceiptDto?> SubmitForVerificationAsync(Guid id)
        {
            var receipt = await _unitOfWork.Repository<GoodsReceipt>().GetByIdAsync(id);
            if (receipt == null || receipt.Status != "Draft") return null;

            receipt.Status = "Pending Verification";
            await _unitOfWork.Repository<GoodsReceipt>().UpdateAsync(receipt);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<GoodsReceiptDto>(receipt);
        }

        public async Task<GoodsReceiptDto?> VerifyAsync(Guid id, Guid verifiedById)
        {
            var receipt = await _unitOfWork.Repository<GoodsReceipt>().GetByIdAsync(id);
            if (receipt == null || receipt.Status != "Pending Verification") return null;

            receipt.Status = "Verified";
            receipt.QualityCheckedAt = DateTime.UtcNow;
            receipt.QualityCheckedById = verifiedById;
            await _unitOfWork.Repository<GoodsReceipt>().UpdateAsync(receipt);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<GoodsReceiptDto>(receipt);
        }

        private string GenerateReceiptNumber()
        {
            return $"GR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
