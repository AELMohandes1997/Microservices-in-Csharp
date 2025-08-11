namespace OrderService.Services;
using OrderService.DTOs;
using OrderService.Models;

public interface IOrderService
{
    Task<OrderDto> CreateOrder(OrderCreateDto createDto);
    Task<OrderDto?> GetOrderByReference(string reference);
    Task<IEnumerable<OrderDto>> GetAllOrders();
    Task<OrderDto?> UpdateOrder(string reference, OrderCreateDto updateDto);
    Task<bool> DeleteOrder(string reference);
}