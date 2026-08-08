using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;

        public AttendanceController(IAttendanceService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAll()
        {
            var records = await _service.GetAllAttendanceAsync();
            return Ok(records);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AttendanceDto>> GetById(Guid id)
        {
            var record = await _service.GetAttendanceByIdAsync(id);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpGet("employee/{employeeId:guid}")]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetByEmployee(Guid employeeId)
        {
            var records = await _service.GetAttendanceByEmployeeAsync(employeeId);
            return Ok(records);
        }

        [HttpGet("daterange")]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var records = await _service.GetAttendanceByDateRangeAsync(startDate, endDate);
            return Ok(records);
        }

        [HttpPost]
        public async Task<ActionResult<AttendanceDto>> Create([FromBody] CreateAttendanceDto dto)
        {
            var record = await _service.CreateAttendanceAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<AttendanceDto>> Update(Guid id, [FromBody] UpdateAttendanceDto dto)
        {
            var record = await _service.UpdateAttendanceAsync(id, dto);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAttendanceAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
