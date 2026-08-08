using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _service;

        public PurchaseOrdersController(IPurchaseOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseOrderDto>>> GetAll()
        {
            var orders = await _service.GetAllPurchaseOrdersAsync();
            return Ok(orders);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PurchaseOrderDto>> GetById(Guid id)
        {
            var order = await _service.GetPurchaseOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<PurchaseOrderDto>> Create([FromBody] CreatePurchaseOrderDto dto)
        {
            var order = await _service.CreatePurchaseOrderAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<PurchaseOrderDto>> Update(Guid id, [FromBody] UpdatePurchaseOrderDto dto)
        {
            var order = await _service.UpdatePurchaseOrderAsync(id, dto);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeletePurchaseOrderAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/submit")]
        public async Task<ActionResult<PurchaseOrderDto>> Submit(Guid id)
        {
            var order = await _service.SubmitForApprovalAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost("{id:guid}/approve")]
        public async Task<ActionResult<PurchaseOrderDto>> Approve(Guid id, [FromQuery] Guid approvedById)
        {
            var order = await _service.ApproveAsync(id, approvedById);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost("{id:guid}/reject")]
        public async Task<ActionResult<PurchaseOrderDto>> Reject(Guid id, [FromBody] object reason)
        {
            var order = await _service.RejectAsync(id, "Rejected");
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
