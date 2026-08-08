using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _service;

        public PayrollController(IPayrollService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PayrollDto>>> GetAll()
        {
            var records = await _service.GetAllPayrollsAsync();
            return Ok(records);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PayrollDto>> GetById(Guid id)
        {
            var record = await _service.GetPayrollByIdAsync(id);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpGet("employee/{employeeId:guid}")]
        public async Task<ActionResult<IEnumerable<PayrollDto>>> GetByEmployee(Guid employeeId)
        {
            var records = await _service.GetPayrollByEmployeeAsync(employeeId);
            return Ok(records);
        }

        [HttpPost]
        public async Task<ActionResult<PayrollDto>> Create([FromBody] CreatePayrollDto dto)
        {
            var record = await _service.CreatePayrollAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<PayrollDto>> Update(Guid id, [FromBody] UpdatePayrollDto dto)
        {
            var record = await _service.UpdatePayrollAsync(id, dto);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeletePayrollAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
