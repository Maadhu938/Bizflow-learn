using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class PurchaseRequisitionService : IPurchaseRequisitionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PurchaseRequisitionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PurchaseRequisitionDto>> GetAllPurchaseRequisitionsAsync()
        {
            var requisitions = await _unitOfWork.Repository<PurchaseRequisition>().GetAllAsync();
            return _mapper.Map<IEnumerable<PurchaseRequisitionDto>>(requisitions);
        }

        public async Task<PurchaseRequisitionDto?> GetPurchaseRequisitionByIdAsync(Guid id)
        {
            var requisition = await _unitOfWork.Repository<PurchaseRequisition>().GetByIdAsync(id);
            return _mapper.Map<PurchaseRequisitionDto>(requisition);
        }

        public async Task<PurchaseRequisitionDto> CreatePurchaseRequisitionAsync(CreatePurchaseRequisitionDto createDto, Guid userId)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(userId);
            if (employee == null) throw new Exception("Employee not found");

            var requisition = new PurchaseRequisition
            {
                Id = Guid.NewGuid(),
                RequisitionNumber = GenerateRequisitionNumber(),
                RequisitionDate = DateTime.UtcNow,
                Status = "Draft",
                Priority = createDto.Priority,
                Notes = createDto.Notes,
                TotalAmount = 0,
                RequestorId = userId,
                CompanyId = employee.CompanyId
            };

            decimal totalAmount = 0;
            foreach (var itemDto in createDto.Items)
            {
                var item = new PurchaseRequisitionItem
                {
                    Id = Guid.NewGuid(),
                    MaterialId = itemDto.MaterialId,
                    Quantity = itemDto.Quantity,
                    UnitOfMeasure = itemDto.UnitOfMeasure,
                    EstimatedUnitPrice = itemDto.EstimatedUnitPrice,
                    EstimatedTotalPrice = itemDto.Quantity * itemDto.EstimatedUnitPrice,
                    Description = itemDto.Description,
                    Notes = itemDto.Notes,
                    PurchaseRequisitionId = requisition.Id
                };
                totalAmount += item.EstimatedTotalPrice;
                await _unitOfWork.Repository<PurchaseRequisitionItem>().AddAsync(item);
            }

            requisition.TotalAmount = totalAmount;
            await _unitOfWork.Repository<PurchaseRequisition>().AddAsync(requisition);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseRequisitionDto>(requisition);
        }

        public async Task<PurchaseRequisitionDto?> UpdatePurchaseRequisitionAsync(Guid id, UpdatePurchaseRequisitionDto updateDto)
        {
            var requisition = await _unitOfWork.Repository<PurchaseRequisition>().GetByIdAsync(id);
            if (requisition == null) return null;

            requisition.RequiredDate = updateDto.RequiredDate;
            requisition.Priority = updateDto.Priority;
            requisition.Notes = updateDto.Notes;
            requisition.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<PurchaseRequisition>().UpdateAsync(requisition);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseRequisitionDto>(requisition);
        }

        public async Task<bool> DeletePurchaseRequisitionAsync(Guid id)
        {
            var requisition = await _unitOfWork.Repository<PurchaseRequisition>().GetByIdAsync(id);
            if (requisition == null) return false;

            await _unitOfWork.Repository<PurchaseRequisition>().DeleteAsync(requisition);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PurchaseRequisitionDto?> SubmitAsync(Guid id)
        {
            var requisition = await _unitOfWork.Repository<PurchaseRequisition>().GetByIdAsync(id);
            if (requisition == null || requisition.Status != "Draft") return null;

            requisition.Status = "Pending";
            requisition.IsSubmitted = true;
            requisition.SubmittedAt = DateTime.UtcNow;
            await _unitOfWork.Repository<PurchaseRequisition>().UpdateAsync(requisition);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseRequisitionDto>(requisition);
        }

        public async Task<PurchaseRequisitionDto?> ApproveAsync(Guid id, Guid approvedById)
        {
            var requisition = await _unitOfWork.Repository<PurchaseRequisition>().GetByIdAsync(id);
            if (requisition == null || requisition.Status != "Pending") return null;

            requisition.Status = "Approved";
            requisition.IsApproved = true;
            requisition.ApprovedAt = DateTime.UtcNow;
            requisition.ApprovedById = approvedById;
            await _unitOfWork.Repository<PurchaseRequisition>().UpdateAsync(requisition);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseRequisitionDto>(requisition);
        }

        public async Task<PurchaseRequisitionDto?> RejectAsync(Guid id, string reason)
        {
            var requisition = await _unitOfWork.Repository<PurchaseRequisition>().GetByIdAsync(id);
            if (requisition == null || requisition.Status != "Pending") return null;

            requisition.Status = "Rejected";
            requisition.IsApproved = false;
            requisition.ApprovedAt = DateTime.UtcNow;
            requisition.RejectionReason = reason;
            await _unitOfWork.Repository<PurchaseRequisition>().UpdateAsync(requisition);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PurchaseRequisitionDto>(requisition);
        }

        private string GenerateRequisitionNumber()
        {
            return $"PR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
