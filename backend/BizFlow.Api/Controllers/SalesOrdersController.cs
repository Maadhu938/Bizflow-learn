using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesOrdersController : ControllerBase
    {
        private readonly ISalesOrderService _service;

        public SalesOrdersController(ISalesOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalesOrderDto>>> GetAll()
        {
            var orders = await _service.GetAllSalesOrdersAsync();
            return Ok(orders);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<SalesOrderDto>> GetById(Guid id)
        {
            var order = await _service.GetSalesOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<SalesOrderDto>> Create([FromBody] CreateSalesOrderDto dto)
        {
            var order = await _service.CreateSalesOrderAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<SalesOrderDto>> Update(Guid id, [FromBody] UpdateSalesOrderDto dto)
        {
            var order = await _service.UpdateSalesOrderAsync(id, dto);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteSalesOrderAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/confirm")]
        public async Task<ActionResult<SalesOrderDto>> Confirm(Guid id)
        {
            var order = await _service.ConfirmAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<ActionResult<SalesOrderDto>> Cancel(Guid id)
        {
            var order = await _service.CancelAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
