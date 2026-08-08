using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _service;

        public LeaveController(ILeaveService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetAll()
        {
            var requests = await _service.GetAllLeaveRequestsAsync();
            return Ok(requests);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<LeaveRequestDto>> GetById(Guid id)
        {
            var request = await _service.GetLeaveRequestByIdAsync(id);
            if (request == null) return NotFound();
            return Ok(request);
        }

        [HttpGet("employee/{employeeId:guid}")]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetByEmployee(Guid employeeId)
        {
            var requests = await _service.GetLeaveRequestsByEmployeeAsync(employeeId);
            return Ok(requests);
        }

        [HttpPost]
        public async Task<ActionResult<LeaveRequestDto>> Create([FromBody] CreateLeaveRequestDto dto)
        {
            var request = await _service.CreateLeaveRequestAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
        }

        [HttpPost("{id:guid}/approve")]
        public async Task<ActionResult<LeaveRequestDto>> Approve(Guid id, [FromQuery] Guid approvedById, [FromBody] ApproveLeaveRequestDto dto)
        {
            var request = await _service.ApproveLeaveRequestAsync(id, dto, approvedById);
            if (request == null) return NotFound();
            return Ok(request);
        }

        [HttpPost("{id:guid}/reject")]
        public async Task<ActionResult<LeaveRequestDto>> Reject(Guid id, [FromQuery] Guid rejectedById, [FromBody] object reason)
        {
            var request = await _service.RejectLeaveRequestAsync(id, "Rejected", rejectedById);
            if (request == null) return NotFound();
            return Ok(request);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteLeaveRequestAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
