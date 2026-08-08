using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class QuotationService : IQuotationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public QuotationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<QuotationDto>> GetAllQuotationsAsync()
        {
            var quotations = await _unitOfWork.Repository<Quotation>().GetAllAsync();
            return _mapper.Map<IEnumerable<QuotationDto>>(quotations);
        }

        public async Task<QuotationDto?> GetQuotationByIdAsync(Guid id)
        {
            var quotation = await _unitOfWork.Repository<Quotation>().GetByIdAsync(id);
            return _mapper.Map<QuotationDto>(quotation);
        }

        public async Task<QuotationDto> CreateQuotationAsync(CreateQuotationDto createDto)
        {
            var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(createDto.CustomerId);
            if (customer == null) throw new Exception("Customer not found");

            var quotation = new Quotation
            {
                Id = Guid.NewGuid(),
                QuotationNumber = GenerateQuotationNumber(),
                QuotationDate = DateTime.UtcNow,
                Status = "Draft",
                SubTotal = 0,
                TaxAmount = 0,
                TotalAmount = 0,
                CustomerId = createDto.CustomerId,
                CompanyId = Guid.Empty,
                Notes = createDto.Notes
            };

            decimal subTotal = 0;
            foreach (var itemDto in createDto.Items)
            {
                var item = new QuotationItem
                {
                    Id = Guid.NewGuid(),
                    Description = itemDto.Description,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.Quantity * itemDto.UnitPrice,
                    QuotationId = quotation.Id
                };
                subTotal += item.TotalPrice;
                await _unitOfWork.Repository<QuotationItem>().AddAsync(item);
            }

            quotation.SubTotal = subTotal;
            quotation.TaxAmount = subTotal * 0.1m;
            quotation.TotalAmount = quotation.SubTotal + quotation.TaxAmount;

            await _unitOfWork.Repository<Quotation>().AddAsync(quotation);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<QuotationDto>(quotation);
        }

        public async Task<QuotationDto?> UpdateQuotationAsync(Guid id, UpdateQuotationDto updateDto)
        {
            var quotation = await _unitOfWork.Repository<Quotation>().GetByIdAsync(id);
            if (quotation == null) return null;

            quotation.ExpiryDate = updateDto.ExpiryDate;
            quotation.Notes = updateDto.Notes;
            quotation.Status = updateDto.Status;
            quotation.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Quotation>().UpdateAsync(quotation);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<QuotationDto>(quotation);
        }

        public async Task<bool> DeleteQuotationAsync(Guid id)
        {
            var quotation = await _unitOfWork.Repository<Quotation>().GetByIdAsync(id);
            if (quotation == null) return false;

            await _unitOfWork.Repository<Quotation>().DeleteAsync(quotation);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<QuotationDto?> SendToCustomerAsync(Guid id)
        {
            var quotation = await _unitOfWork.Repository<Quotation>().GetByIdAsync(id);
            if (quotation == null || quotation.Status != "Draft") return null;

            quotation.Status = "Sent";
            quotation.ModifiedAt = DateTime.UtcNow;
            await _unitOfWork.Repository<Quotation>().UpdateAsync(quotation);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<QuotationDto>(quotation);
        }

        public async Task<QuotationDto?> ConvertToSalesOrderAsync(Guid id)
        {
            var quotation = await _unitOfWork.Repository<Quotation>().GetByIdAsync(id);
            if (quotation == null || quotation.Status != "Sent") return null;

            quotation.Status = "Converted";
            quotation.ModifiedAt = DateTime.UtcNow;
            await _unitOfWork.Repository<Quotation>().UpdateAsync(quotation);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<QuotationDto>(quotation);
        }

        private string GenerateQuotationNumber()
        {
            return $"QUO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
