namespace ProductService.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProductService.DTOs;
using ProductService.Data;
using ProductService.Models;

public class PS : IProductService
{
    private readonly ProductDbContext _context;
    private readonly ILogger<PS> _logger;

    public PS(ProductDbContext context, ILogger<PS> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<ProductGenericDto>> GetAll()
    {
        return await _context.Products
            .Select(p => new ProductGenericDto(
                p.Id, p.Name, p.Price, p.QuantityInStock,
                p.CreatedAt, p.UpdatedAt))
            .ToListAsync()
            .ConfigureAwait(false);
    }

    public async Task<ProductGenericDto?> GetById(int id)
    {
        return await _context.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductGenericDto(
                p.Id, p.Name, p.Price, p.QuantityInStock,
                p.CreatedAt, p.UpdatedAt))
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);
    }

    public async Task<ProductGenericDto> Create(ProductCreateDto createDto)
    {
        var product = new Product
        {
            Name = createDto.Name,
            Price = createDto.Price,
            QuantityInStock = createDto.QuantityInStock
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync().ConfigureAwait(false);

        return new ProductGenericDto(
            product.Id, product.Name, product.Price, product.QuantityInStock,
            product.CreatedAt, product.UpdatedAt);
    }

    public async Task<ProductGenericDto?> Update(int id, ProductUpdateDto updateDto)
    {
        var product = await _context.Products.FindAsync(id).ConfigureAwait(false);
        if (product == null) return null;

        product.Name = updateDto.Name;
        product.Price = updateDto.Price;
        product.QuantityInStock = updateDto.QuantityInStock;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync().ConfigureAwait(false);

        return new ProductGenericDto(
            product.Id, product.Name, product.Price, product.QuantityInStock,
            product.CreatedAt, product.UpdatedAt);
    }

    public async Task<bool> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id).ConfigureAwait(false);
        if (product == null) return false;

        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync().ConfigureAwait(false);
        return true;
    }

    public async Task<ProductStockDto> CheckStock(int productId)
    {
        var product = await _context.Products
            .Where(p => p.Id == productId && !p.IsDeleted)
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);

        if (product == null)
            return new ProductStockDto(productId, 0);

        return new ProductStockDto(product.Id, product.QuantityInStock);
    }

    public async Task<ProductValidationDto> ValidateProduct(int productId)
    {
        var exists = await _context.Products
            .AnyAsync(p => p.Id == productId && !p.IsDeleted)
            .ConfigureAwait(false);
            
        return new ProductValidationDto(exists, exists ? productId : null);
    }
}