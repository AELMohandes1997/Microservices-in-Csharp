namespace ProductService.DTOs;

public record ProductCreateDto(string Name, decimal Price, int QuantityInStock);
public record ProductUpdateDto(string Name, decimal Price, int QuantityInStock);
public record ProductGenericDto(
    int Id, string Name, decimal Price, int QuantityInStock,
    DateTime CreatedAt, DateTime? UpdatedAt);
public record ProductStockDto(int ProductId, int AvailableQuantity);
public record ProductValidationDto(bool IsValid, int? ProductId = null);