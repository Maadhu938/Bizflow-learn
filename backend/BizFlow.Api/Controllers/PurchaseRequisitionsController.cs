using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseRequisitionsController : ControllerBase
    {
        private readonly IPurchaseRequisitionService _service;

        public PurchaseRequisitionsController(IPurchaseRequisitionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseRequisitionDto>>> GetAll()
        {
            var requisitions = await _service.GetAllPurchaseRequisitionsAsync();
            return Ok(requisitions);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PurchaseRequisitionDto>> GetById(Guid id)
        {
            var requisition = await _service.GetPurchaseRequisitionByIdAsync(id);
            if (requisition == null) return NotFound();
            return Ok(requisition);
        }

        [HttpPost]
        public async Task<ActionResult<PurchaseRequisitionDto>> Create([FromBody] CreatePurchaseRequisitionDto dto, [FromQuery] Guid userId)
        {
            var requisition = await _service.CreatePurchaseRequisitionAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = requisition.Id }, requisition);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<PurchaseRequisitionDto>> Update(Guid id, [FromBody] UpdatePurchaseRequisitionDto dto)
        {
            var requisition = await _service.UpdatePurchaseRequisitionAsync(id, dto);
            if (requisition == null) return NotFound();
            return Ok(requisition);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeletePurchaseRequisitionAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/submit")]
        public async Task<ActionResult<PurchaseRequisitionDto>> Submit(Guid id)
        {
            var requisition = await _service.SubmitAsync(id);
            if (requisition == null) return NotFound();
            return Ok(requisition);
        }

        [HttpPost("{id:guid}/approve")]
        public async Task<ActionResult<PurchaseRequisitionDto>> Approve(Guid id, [FromQuery] Guid approvedById)
        {
            var requisition = await _service.ApproveAsync(id, approvedById);
            if (requisition == null) return NotFound();
            return Ok(requisition);
        }

        [HttpPost("{id:guid}/reject")]
        public async Task<ActionResult<PurchaseRequisitionDto>> Reject(Guid id, [FromBody] object reason)
        {
            var requisition = await _service.RejectAsync(id, "Rejected");
            if (requisition == null) return NotFound();
            return Ok(requisition);
        }
    }
}
