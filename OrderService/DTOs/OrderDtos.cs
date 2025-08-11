namespace OrderService.DTOs;

public record OrderItemCreateDto(int ProductId, int Quantity);
public record OrderCreateDto(List<OrderItemCreateDto> Items);

public record OrderItemDto(
    int ProductId, int Quantity, decimal UnitPrice, DateTime CreatedAt);

public record OrderDto(
    string Reference, DateTime OrderDate, decimal TotalAmount,
    List<OrderItemDto> Items, DateTime CreatedAt, DateTime? UpdatedAt);