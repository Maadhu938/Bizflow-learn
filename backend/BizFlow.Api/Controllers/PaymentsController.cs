using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentsController(IPaymentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAll()
        {
            var payments = await _service.GetAllPaymentsAsync();
            return Ok(payments);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PaymentDto>> GetById(Guid id)
        {
            var payment = await _service.GetPaymentByIdAsync(id);
            if (payment == null) return NotFound();
            return Ok(payment);
        }

        [HttpPost]
        public async Task<ActionResult<PaymentDto>> Create([FromBody] CreatePaymentDto dto, [FromQuery] Guid userId)
        {
            var payment = await _service.CreatePaymentAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<PaymentDto>> Update(Guid id, [FromBody] UpdatePaymentDto dto)
        {
            var payment = await _service.UpdatePaymentAsync(id, dto);
            if (payment == null) return NotFound();
            return Ok(payment);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeletePaymentAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/process")]
        public async Task<ActionResult<PaymentDto>> Process(Guid id)
        {
            var payment = await _service.ProcessPaymentAsync(id);
            if (payment == null) return NotFound();
            return Ok(payment);
        }
    }
}
