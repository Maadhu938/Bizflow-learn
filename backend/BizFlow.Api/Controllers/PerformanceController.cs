using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController : ControllerBase
    {
        private readonly IPerformanceService _service;

        public PerformanceController(IPerformanceService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PerformanceReviewDto>>> GetAll()
        {
            var reviews = await _service.GetAllPerformanceReviewsAsync();
            return Ok(reviews);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PerformanceReviewDto>> GetById(Guid id)
        {
            var review = await _service.GetPerformanceReviewByIdAsync(id);
            if (review == null) return NotFound();
            return Ok(review);
        }

        [HttpGet("employee/{employeeId:guid}")]
        public async Task<ActionResult<IEnumerable<PerformanceReviewDto>>> GetByEmployee(Guid employeeId)
        {
            var reviews = await _service.GetPerformanceReviewsByEmployeeAsync(employeeId);
            return Ok(reviews);
        }

        [HttpPost]
        public async Task<ActionResult<PerformanceReviewDto>> Create([FromBody] CreatePerformanceReviewDto dto)
        {
            var review = await _service.CreatePerformanceReviewAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = review.Id }, review);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<PerformanceReviewDto>> Update(Guid id, [FromBody] UpdatePerformanceReviewDto dto)
        {
            var review = await _service.UpdatePerformanceReviewAsync(id, dto);
            if (review == null) return NotFound();
            return Ok(review);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeletePerformanceReviewAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
