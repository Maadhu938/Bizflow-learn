using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveriesController : ControllerBase
    {
        private readonly IDeliveryService _service;

        public DeliveriesController(IDeliveryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeliveryDto>>> GetAll()
        {
            var deliveries = await _service.GetAllDeliveriesAsync();
            return Ok(deliveries);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<DeliveryDto>> GetById(Guid id)
        {
            var delivery = await _service.GetDeliveryByIdAsync(id);
            if (delivery == null) return NotFound();
            return Ok(delivery);
        }

        [HttpPost]
        public async Task<ActionResult<DeliveryDto>> Create([FromBody] CreateDeliveryDto dto)
        {
            var delivery = await _service.CreateDeliveryAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = delivery.Id }, delivery);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<DeliveryDto>> Update(Guid id, [FromBody] UpdateDeliveryDto dto)
        {
            var delivery = await _service.UpdateDeliveryAsync(id, dto);
            if (delivery == null) return NotFound();
            return Ok(delivery);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteDeliveryAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/ship")]
        public async Task<ActionResult<DeliveryDto>> Ship(Guid id, [FromQuery] Guid shippedById)
        {
            var delivery = await _service.ShipAsync(id, shippedById);
            if (delivery == null) return NotFound();
            return Ok(delivery);
        }

        [HttpPost("{id:guid}/deliver")]
        public async Task<ActionResult<DeliveryDto>> Deliver(Guid id, [FromQuery] Guid deliveredById)
        {
            var delivery = await _service.DeliverAsync(id, deliveredById);
            if (delivery == null) return NotFound();
            return Ok(delivery);
        }
    }
}
