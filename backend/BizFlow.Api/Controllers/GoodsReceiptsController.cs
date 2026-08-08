using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoodsReceiptsController : ControllerBase
    {
        private readonly IGoodsReceiptService _service;

        public GoodsReceiptsController(IGoodsReceiptService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GoodsReceiptDto>>> GetAll()
        {
            var receipts = await _service.GetAllGoodsReceiptsAsync();
            return Ok(receipts);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GoodsReceiptDto>> GetById(Guid id)
        {
            var receipt = await _service.GetGoodsReceiptByIdAsync(id);
            if (receipt == null) return NotFound();
            return Ok(receipt);
        }

        [HttpPost]
        public async Task<ActionResult<GoodsReceiptDto>> Create([FromBody] CreateGoodsReceiptDto dto, [FromQuery] Guid userId)
        {
            var receipt = await _service.CreateGoodsReceiptAsync(dto, userId);
            return CreatedAtAction(nameof(GetById), new { id = receipt.Id }, receipt);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<GoodsReceiptDto>> Update(Guid id, [FromBody] UpdateGoodsReceiptDto dto)
        {
            var receipt = await _service.UpdateGoodsReceiptAsync(id, dto);
            if (receipt == null) return NotFound();
            return Ok(receipt);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteGoodsReceiptAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("{id:guid}/submit")]
        public async Task<ActionResult<GoodsReceiptDto>> Submit(Guid id)
        {
            var receipt = await _service.SubmitForVerificationAsync(id);
            if (receipt == null) return NotFound();
            return Ok(receipt);
        }

        [HttpPost("{id:guid}/verify")]
        public async Task<ActionResult<GoodsReceiptDto>> Verify(Guid id, [FromQuery] Guid verifiedById)
        {
            var receipt = await _service.VerifyAsync(id, verifiedById);
            if (receipt == null) return NotFound();
            return Ok(receipt);
        }
    }
}
