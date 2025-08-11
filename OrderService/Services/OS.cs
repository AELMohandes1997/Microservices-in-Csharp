namespace OrderService.Services;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Clients;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
public class OS : IOrderService
{
    private readonly OrderDbContext _context;
    private readonly IProductApiClient _productApiClient;
    private readonly ILogger<OS> _logger;

    public OS(
        OrderDbContext context,
        IProductApiClient productApiClient,
        ILogger<OS> logger)
    {
        _context = context;
        _productApiClient = productApiClient;
        _logger = logger;
    }

    public async Task<OrderDto> CreateOrder(OrderCreateDto createDto)
    {
        try
        {
           
            foreach (var item in createDto.Items)
            {
                var isValid = await _productApiClient.ValidateProduct(item.ProductId)
                    .ConfigureAwait(false);
                
                if (!isValid)
                {
                    _logger.LogWarning($"Invalid product ID: {item.ProductId}");
                    throw new ArgumentException($"Product {item.ProductId} is invalid");
                }

                var availableStock = await _productApiClient.CheckStock(item.ProductId)
                    .ConfigureAwait(false);
                    
                if (availableStock < item.Quantity)
                {
                    _logger.LogWarning($"Insufficient stock for product {item.ProductId}");
                    throw new InvalidOperationException(
                        $"Not enough stock for product {item.ProductId}");
                }
            }

            
            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0;

            foreach (var item in createDto.Items)
            {
                var price = await _productApiClient.GetProductPrice(item.ProductId)
                    .ConfigureAwait(false);
                    
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = price
                };
                
                orderItems.Add(orderItem);
                totalAmount += item.Quantity * price;
            }

            
            var order = new Order
            {
                Items = orderItems,
                TotalAmount = totalAmount
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync().ConfigureAwait(false);

            return MapToDto(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            throw;
        }
    }

    public async Task<OrderDto?> GetOrderByReference(string reference)
    {
        try
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Reference == reference)
                .ConfigureAwait(false);

            return order == null ? null : MapToDto(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting order {reference}");
            throw;
        }
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrders()
    {
        try
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                .ToListAsync()
                .ConfigureAwait(false);

            return orders.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all orders");
            throw;
        }
    }

    public async Task<OrderDto?> UpdateOrder(string reference, OrderCreateDto updateDto)
    {
        try
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Reference == reference)
                .ConfigureAwait(false);

            if (order == null) return null;

            
            foreach (var item in updateDto.Items)
            {
                var isValid = await _productApiClient.ValidateProduct(item.ProductId)
                    .ConfigureAwait(false);
                
                if (!isValid)
                    throw new ArgumentException($"Product {item.ProductId} is invalid");

                var availableStock = await _productApiClient.CheckStock(item.ProductId)
                    .ConfigureAwait(false);
                    
                if (availableStock < item.Quantity)
                    throw new InvalidOperationException(
                        $"Not enough stock for product {item.ProductId}");
            }

            
            _context.OrderItems.RemoveRange(order.Items);
            
            
            decimal totalAmount = 0;
            foreach (var item in updateDto.Items)
            {
                var price = await _productApiClient.GetProductPrice(item.ProductId)
                    .ConfigureAwait(false);
                    
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = price
                };
                
                order.Items.Add(orderItem);
                totalAmount += item.Quantity * price;
            }

            order.TotalAmount = totalAmount;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync().ConfigureAwait(false);

            return MapToDto(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating order {reference}");
            throw;
        }
    }

    public async Task<bool> DeleteOrder(string reference)
    {
        try
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Reference == reference)
                .ConfigureAwait(false);

            if (order == null) return false;

            order.IsDeleted = true;
            order.DeletedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync().ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting order {reference}");
            throw;
        }
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto(
            order.Reference,
            order.OrderDate,
            order.TotalAmount,
            order.Items.Select(i => new OrderItemDto(
                i.ProductId,
                i.Quantity,
                i.UnitPrice,
                i.CreatedAt)).ToList(),
            order.CreatedAt,
            order.UpdatedAt);
    }
}