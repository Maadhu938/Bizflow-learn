using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;

namespace BizFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WarehousesController : ControllerBase
    {
        private readonly IWarehouseService _warehouseService;
        private readonly ILogger<WarehousesController> _logger;

        public WarehousesController(IWarehouseService warehouseService, ILogger<WarehousesController> logger)
        {
            _warehouseService = warehouseService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarehouseDto>>> GetAll()
        {
            try
            {
                var warehouses = await _warehouseService.GetAllWarehousesAsync();
                return Ok(warehouses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving warehouses");
                return StatusCode(500, "An error occurred while retrieving warehouses");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseDto>> GetById(Guid id)
        {
            try
            {
                var warehouse = await _warehouseService.GetWarehouseByIdAsync(id);
                if (warehouse == null)
                    return NotFound($"Warehouse with ID {id} not found");

                return Ok(warehouse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving warehouse {WarehouseId}", id);
                return StatusCode(500, "An error occurred while retrieving the warehouse");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<WarehouseDto>> Create([FromBody] CreateWarehouseDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var warehouse = await _warehouseService.CreateWarehouseAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = warehouse.Id }, warehouse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating warehouse");
                return StatusCode(500, "An error occurred while creating the warehouse");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<WarehouseDto>> Update(Guid id, [FromBody] UpdateWarehouseDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var warehouse = await _warehouseService.UpdateWarehouseAsync(id, dto);
                if (warehouse == null)
                    return NotFound($"Warehouse with ID {id} not found");

                return Ok(warehouse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating warehouse {WarehouseId}", id);
                return StatusCode(500, "An error occurred while updating the warehouse");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _warehouseService.DeleteWarehouseAsync(id);
                if (!result)
                    return NotFound($"Warehouse with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting warehouse {WarehouseId}", id);
                return StatusCode(500, "An error occurred while deleting the warehouse");
            }
        }

        [HttpPost("{id}/activate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Activate(Guid id)
        {
            try
            {
                var result = await _warehouseService.ActivateWarehouseAsync(id);
                if (!result)
                    return NotFound($"Warehouse with ID {id} not found");

                return Ok(new { message = "Warehouse activated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating warehouse {WarehouseId}", id);
                return StatusCode(500, "An error occurred while activating the warehouse");
            }
        }

        [HttpPost("{id}/deactivate")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Deactivate(Guid id)
        {
            try
            {
                var result = await _warehouseService.DeactivateWarehouseAsync(id);
                if (!result)
                    return NotFound($"Warehouse with ID {id} not found");

                return Ok(new { message = "Warehouse deactivated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating warehouse {WarehouseId}", id);
                return StatusCode(500, "An error occurred while deactivating the warehouse");
            }
        }

        [HttpGet("{id}/stock")]
        public async Task<ActionResult<IEnumerable<StockDto>>> GetStock(Guid id)
        {
            try
            {
                var stock = await _warehouseService.GetStockByWarehouseAsync(id);
                return Ok(stock);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stock for warehouse {WarehouseId}", id);
                return StatusCode(500, "An error occurred while retrieving stock");
            }
        }

        [HttpGet("stock-movements")]
        public async Task<ActionResult<IEnumerable<StockMovementDto>>> GetStockMovements(
            [FromQuery] Guid? warehouseId,
            [FromQuery] Guid? materialId)
        {
            try
            {
                var movements = await _warehouseService.GetStockMovementsAsync(warehouseId, materialId);
                return Ok(movements);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stock movements");
                return StatusCode(500, "An error occurred while retrieving stock movements");
            }
        }

        [HttpPost("stock-movements")]
        [Authorize(Roles = "Admin,Manager,WarehouseStaff")]
        public async Task<ActionResult<StockMovementDto>> CreateStockMovement([FromBody] CreateStockMovementDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var parsedUserId))
                    return Unauthorized("User ID not found in token");

                var movement = await _warehouseService.CreateStockMovementAsync(dto, parsedUserId);
                return Ok(movement);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock movement");
                return StatusCode(500, "An error occurred while creating the stock movement");
            }
        }
    }
}
