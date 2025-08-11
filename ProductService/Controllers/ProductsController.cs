namespace ProductService.Controllers;
using Microsoft.AspNetCore.Mvc;
using ProductService.DTOs;
using ProductService.Services;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductService productService,
        ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductGenericDto>>> GetAll()
    {
        try
        {
            var products = await _productService.GetAll().ConfigureAwait(false);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all products");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductGenericDto>> GetById(int id)
    {
        try
        {
            var product = await _productService.GetById(id).ConfigureAwait(false);
            if (product == null) return NotFound();
            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting product with ID {id}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<ProductGenericDto>> Create([FromBody] ProductCreateDto createDto)
    {
        try
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var product = await _productService.Create(createDto).ConfigureAwait(false);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var product = await _productService.Update(id, updateDto).ConfigureAwait(false);
            if (product == null) return NotFound();
            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating product with ID {id}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var success = await _productService.Delete(id).ConfigureAwait(false);
            if (!success) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting product with ID {id}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{productId}/stock")]
    public async Task<ActionResult<ProductStockDto>> CheckStock(int productId)
    {
        try
        {
            var stock = await _productService.CheckStock(productId).ConfigureAwait(false);
            return Ok(stock);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error checking stock for product {productId}");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("validate")]
    public async Task<ActionResult<ProductValidationDto>> ValidateProduct([FromBody] int productId)
    {
        try
        {
            var validation = await _productService.ValidateProduct(productId).ConfigureAwait(false);
            return Ok(validation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error validating product {productId}");
            return StatusCode(500, "Internal server error");
        }
    }
}