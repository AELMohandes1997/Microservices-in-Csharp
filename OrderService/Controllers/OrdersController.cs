namespace OrderService.Controllers;

using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.Services;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderService orderService,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] OrderCreateDto createDto)
    {
        try
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var order = await _orderService.CreateOrder(createDto).ConfigureAwait(false);
            return CreatedAtAction(
                nameof(GetByReference), 
                new { reference = order.Reference }, 
                order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{reference}")]
    public async Task<ActionResult<OrderDto>> GetByReference(string reference)
    {
        try
        {
            var order = await _orderService.GetOrderByReference(reference).ConfigureAwait(false);
            if (order == null) return NotFound();
            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting order {reference}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
    {
        try
        {
            var orders = await _orderService.GetAllOrders().ConfigureAwait(false);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all orders");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{reference}")]
    public async Task<IActionResult> Update(string reference, [FromBody] OrderCreateDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var order = await _orderService.UpdateOrder(reference, updateDto).ConfigureAwait(false);
            if (order == null) return NotFound();
            return Ok(order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating order {reference}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{reference}")]
    public async Task<IActionResult> Delete(string reference)
    {
        try
        {
            var success = await _orderService.DeleteOrder(reference).ConfigureAwait(false);
            if (!success) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting order {reference}");
            return StatusCode(500, "Internal server error");
        }
    }
}