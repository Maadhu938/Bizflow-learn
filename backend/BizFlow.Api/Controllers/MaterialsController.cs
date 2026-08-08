using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MaterialsController : ControllerBase
    {
        private readonly IMaterialService _materialService;
        private readonly ILogger<MaterialsController> _logger;

        public MaterialsController(IMaterialService materialService, ILogger<MaterialsController> logger)
        {
            _materialService = materialService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaterialDto>>> GetAll()
        {
            try
            {
                var materials = await _materialService.GetAllMaterialsAsync();
                return Ok(materials);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving materials");
                return StatusCode(500, "An error occurred while retrieving materials");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MaterialDto>> GetById(Guid id)
        {
            try
            {
                var material = await _materialService.GetMaterialByIdAsync(id);
                if (material == null)
                    return NotFound($"Material with ID {id} not found");

                return Ok(material);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving material {MaterialId}", id);
                return StatusCode(500, "An error occurred while retrieving the material");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<MaterialDto>> Create([FromBody] CreateMaterialDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var material = await _materialService.CreateMaterialAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = material.Id }, material);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating material");
                return StatusCode(500, "An error occurred while creating the material");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<MaterialDto>> Update(Guid id, [FromBody] UpdateMaterialDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var material = await _materialService.UpdateMaterialAsync(id, dto);
                if (material == null)
                    return NotFound($"Material with ID {id} not found");

                return Ok(material);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating material {MaterialId}", id);
                return StatusCode(500, "An error occurred while updating the material");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _materialService.DeleteMaterialAsync(id);
                if (!result)
                    return NotFound($"Material with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting material {MaterialId}", id);
                return StatusCode(500, "An error occurred while deleting the material");
            }
        }

        [HttpPost("{id}/activate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Activate(Guid id)
        {
            try
            {
                var result = await _materialService.ActivateMaterialAsync(id);
                if (!result)
                    return NotFound($"Material with ID {id} not found");

                return Ok(new { message = "Material activated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating material {MaterialId}", id);
                return StatusCode(500, "An error occurred while activating the material");
            }
        }

        [HttpPost("{id}/deactivate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            try
            {
                var result = await _materialService.DeactivateMaterialAsync(id);
                if (!result)
                    return NotFound($"Material with ID {id} not found");

                return Ok(new { message = "Material deactivated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating material {MaterialId}", id);
                return StatusCode(500, "An error occurred while deactivating the material");
            }
        }
    }
}
