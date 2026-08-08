using AutoMapper;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PaymentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
        {
            var payments = await _unitOfWork.Repository<Payment>().GetAllAsync();
            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }

        public async Task<PaymentDto?> GetPaymentByIdAsync(Guid id)
        {
            var payment = await _unitOfWork.Repository<Payment>().GetByIdAsync(id);
            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto createDto, Guid userId)
        {
            if (!createDto.InvoiceId.HasValue)
                throw new Exception("InvoiceId is required");

            var invoice = await _unitOfWork.Repository<Invoice>().GetByIdAsync(createDto.InvoiceId.Value);
            if (invoice == null) throw new Exception("Invoice not found");

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                PaymentNumber = GeneratePaymentNumber(),
                PaymentDate = createDto.PaymentDate,
                PaymentType = createDto.PaymentType,
                PaymentMethod = createDto.PaymentMethod,
                ReferenceNumber = createDto.ReferenceNumber,
                Amount = createDto.Amount,
                Currency = invoice.Currency ?? "USD",
                ExchangeRate = 1,
                AmountInCompanyCurrency = createDto.Amount,
                Status = "Completed",
                IsCleared = false,
                InvoiceId = createDto.InvoiceId ?? Guid.Empty,
                CustomerId = createDto.CustomerId,
                CompanyId = Guid.Empty,
                ProcessedById = userId,
                Notes = createDto.Notes
            };

            await _unitOfWork.Repository<Payment>().AddAsync(payment);
            await _unitOfWork.SaveChangesAsync();

            invoice.PaidAmount += payment.Amount;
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

            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto?> UpdatePaymentAsync(Guid id, UpdatePaymentDto updateDto)
        {
            var payment = await _unitOfWork.Repository<Payment>().GetByIdAsync(id);
            if (payment == null) return null;

            payment.Notes = updateDto.Notes;
            payment.ReferenceNumber = updateDto.ReferenceNumber;
            payment.ModifiedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Payment>().UpdateAsync(payment);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<bool> DeletePaymentAsync(Guid id)
        {
            var payment = await _unitOfWork.Repository<Payment>().GetByIdAsync(id);
            if (payment == null) return false;

            await _unitOfWork.Repository<Payment>().DeleteAsync(payment);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PaymentDto?> ProcessPaymentAsync(Guid id)
        {
            var payment = await _unitOfWork.Repository<Payment>().GetByIdAsync(id);
            if (payment == null || payment.Status != "Completed") return null;

            payment.IsCleared = true;
            payment.ClearedDate = DateTime.UtcNow;
            await _unitOfWork.Repository<Payment>().UpdateAsync(payment);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PaymentDto>(payment);
        }

        private string GeneratePaymentNumber()
        {
            return $"PAY-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
