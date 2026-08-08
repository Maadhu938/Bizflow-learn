using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InvoiceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InvoiceDto>> GetAllInvoicesAsync()
        {
            var invoices = await _unitOfWork.Repository<Invoice>().GetAllAsync();
            return _mapper.Map<IEnumerable<InvoiceDto>>(invoices);
        }

        public async Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id)
        {
            var invoice = await _unitOfWork.Repository<Invoice>().GetByIdAsync(id);
            return _mapper.Map<InvoiceDto>(invoice);
        }

        public async Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto createDto)
        {
            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                InvoiceNumber = GenerateInvoiceNumber(),
                InvoiceDate = DateTime.UtcNow,
                DueDate = createDto.DueDate,
                Status = "Draft",
                SubTotal = 0,
                TaxAmount = 0,
                TotalAmount = 0,
                PaidAmount = 0,
                BalanceAmount = 0,
                IsPaid = false,
                IsOverdue = false,
                PaymentStatus = "Unpaid",
                CustomerId = createDto.CustomerId,
                SalesOrderId = createDto.SalesOrderId,
                CompanyId = Guid.Empty,
                Notes = createDto.Notes
            };

            decimal subTotal = 0;
            foreach (var itemDto in createDto.Items)
            {
                var item = new InvoiceItem
                {
                    Id = Guid.NewGuid(),
                    Description = itemDto.Description,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.Quantity * itemDto.UnitPrice,
                    DiscountPercent = 0,
                    DiscountAmount = 0,
                    NetPrice = itemDto.UnitPrice,
                    TaxPercent = 0,
                    TaxAmount = 0,
                    LineTotal = itemDto.Quantity * itemDto.UnitPrice,
                    InvoiceId = invoice.Id
                };
                subTotal += item.LineTotal;
                await _unitOfWork.Repository<InvoiceItem>().AddAsync(item);
            }

            invoice.SubTotal = subTotal;
            invoice.TaxAmount = subTotal * 0.1m;
            invoice.TotalAmount = invoice.SubTotal + invoice.TaxAmount;
            invoice.BalanceAmount = invoice.TotalAmount;

            await _unitOfWork.Repository<Invoice>().AddAsync(invoice);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<InvoiceDto>(invoice);
        }

        public async Task<InvoiceDto?> UpdateInvoiceAsync(Guid id, UpdateInvoiceDto updateDto)
        {
            var invoice = await _unitOfWork.Repository<Invoice>().GetByIdAsync(id);
            if (invoice == null) return null;

            invoice.DueDate = updateDto.DueDate;
            invoice.Notes = updateDto.Notes;
            invoice.Status = updateDto.Status;
            invoice.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Invoice>().UpdateAsync(invoice);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<InvoiceDto>(invoice);
        }

        public async Task<bool> DeleteInvoiceAsync(Guid id)
        {
            var invoice = await _unitOfWork.Repository<Invoice>().GetByIdAsync(id);
            if (invoice == null) return false;

            await _unitOfWork.Repository<Invoice>().DeleteAsync(invoice);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<InvoiceDto?> SubmitAsync(Guid id)
        {
            var invoice = await _unitOfWork.Repository<Invoice>().GetByIdAsync(id);
            if (invoice == null || invoice.Status != "Draft") return null;

            invoice.Status = "Submitted";
            await _unitOfWork.Repository<Invoice>().UpdateAsync(invoice);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<InvoiceDto>(invoice);
        }

        public async Task<InvoiceDto?> MarkAsPaidAsync(Guid id, decimal paidAmount)
        {
            var invoice = await _unitOfWork.Repository<Invoice>().GetByIdAsync(id);
            if (invoice == null) return null;

            invoice.PaidAmount += paidAmount;
            invoice.BalanceAmount = invoice.TotalAmount - invoice.PaidAmount;
            invoice.IsPaid = invoice.BalanceAmount <= 0;
            invoice.PaymentStatus = invoice.IsPaid ? "Paid" : "Partially Paid";
            if (invoice.IsPaid)
            {
                invoice.PaidDate = DateTime.UtcNow;
                invoice.Status = "Paid";
            }

            await _unitOfWork.Repository<Invoice>().UpdateAsync(invoice);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<InvoiceDto>(invoice);
        }

        public async Task<InvoiceDto?> CancelAsync(Guid id)
        {
            var invoice = await _unitOfWork.Repository<Invoice>().GetByIdAsync(id);
            if (invoice == null || invoice.Status == "Paid") return null;

            invoice.Status = "Cancelled";
            await _unitOfWork.Repository<Invoice>().UpdateAsync(invoice);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<InvoiceDto>(invoice);
        }

        private string GenerateInvoiceNumber()
        {
            return $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
