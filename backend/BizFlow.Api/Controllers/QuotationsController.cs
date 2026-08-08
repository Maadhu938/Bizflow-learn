using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotationsController : ControllerBase
    {
        private readonly IQuotationService _service;

        public QuotationsController(IQuotationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuotationDto>>> GetAll()
        {
            var quotations = await _service.GetAllQuotationsAsync();
            return Ok(quotations);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<QuotationDto>> GetById(Guid id)
        {
            var quotation = await _service.GetQuotationByIdAsync(id);
            if (quotation == null) return NotFound();
            return Ok(quotation);
        }

        [HttpPost]
        public async Task<ActionResult<QuotationDto>> Create([FromBody] CreateQuotationDto dto)
        {
            var quotation = await _service.CreateQuotationAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = quotation.Id }, quotation);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<QuotationDto>> Update(Guid id, [FromBody] UpdateQuotationDto dto)
        {
            var quotation = await _service.UpdateQuotationAsync(id, dto);
            if (quotation == null) return NotFound();
            return Ok(quotation);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteQuotationAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/send")]
        public async Task<ActionResult<QuotationDto>> Send(Guid id)
        {
            var quotation = await _service.SendToCustomerAsync(id);
            if (quotation == null) return NotFound();
            return Ok(quotation);
        }

        [HttpPost("{id:guid}/convert")]
        public async Task<ActionResult<QuotationDto>> Convert(Guid id)
        {
            var quotation = await _service.ConvertToSalesOrderAsync(id);
            if (quotation == null) return NotFound();
            return Ok(quotation);
        }
    }
}
