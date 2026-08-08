using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductionOrdersController : ControllerBase
    {
        private readonly IProductionOrderService _service;

        public ProductionOrdersController(IProductionOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductionOrderDto>>> GetAll()
        {
            var orders = await _service.GetAllProductionOrdersAsync();
            return Ok(orders);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ProductionOrderDto>> GetById(Guid id)
        {
            var order = await _service.GetProductionOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<ProductionOrderDto>> Create([FromBody] CreateProductionOrderDto dto)
        {
            var order = await _service.CreateProductionOrderAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ProductionOrderDto>> Update(Guid id, [FromBody] UpdateProductionOrderDto dto)
        {
            var order = await _service.UpdateProductionOrderAsync(id, dto);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteProductionOrderAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/start")]
        public async Task<ActionResult<ProductionOrderDto>> Start(Guid id)
        {
            var order = await _service.StartProductionAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost("{id:guid}/complete")]
        public async Task<ActionResult<ProductionOrderDto>> Complete(Guid id, [FromQuery] int producedQuantity, [FromQuery] int rejectedQuantity)
        {
            var order = await _service.CompleteProductionAsync(id, producedQuantity, rejectedQuantity);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
