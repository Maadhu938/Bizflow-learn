using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _service;

        public InvoicesController(IInvoiceService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvoiceDto>>> GetAll()
        {
            var invoices = await _service.GetAllInvoicesAsync();
            return Ok(invoices);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<InvoiceDto>> GetById(Guid id)
        {
            var invoice = await _service.GetInvoiceByIdAsync(id);
            if (invoice == null) return NotFound();
            return Ok(invoice);
        }

        [HttpPost]
        public async Task<ActionResult<InvoiceDto>> Create([FromBody] CreateInvoiceDto dto)
        {
            var invoice = await _service.CreateInvoiceAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<InvoiceDto>> Update(Guid id, [FromBody] UpdateInvoiceDto dto)
        {
            var invoice = await _service.UpdateInvoiceAsync(id, dto);
            if (invoice == null) return NotFound();
            return Ok(invoice);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteInvoiceAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/submit")]
        public async Task<ActionResult<InvoiceDto>> Submit(Guid id)
        {
            var invoice = await _service.SubmitAsync(id);
            if (invoice == null) return NotFound();
            return Ok(invoice);
        }

        [HttpPost("{id:guid}/markpaid")]
        public async Task<ActionResult<InvoiceDto>> MarkAsPaid(Guid id, [FromQuery] decimal paidAmount)
        {
            var invoice = await _service.MarkAsPaidAsync(id, paidAmount);
            if (invoice == null) return NotFound();
            return Ok(invoice);
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<ActionResult<InvoiceDto>> Cancel(Guid id)
        {
            var invoice = await _service.CancelAsync(id);
            if (invoice == null) return NotFound();
            return Ok(invoice);
        }
    }
}
