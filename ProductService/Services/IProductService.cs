namespace ProductService.Services;
using ProductService.DTOs;
public interface IProductService
{
    Task<IEnumerable<ProductGenericDto>> GetAll();
    Task<ProductGenericDto?> GetById(int id);
    Task<ProductGenericDto> Create(ProductCreateDto createDto);
    Task<ProductGenericDto?> Update(int id, ProductUpdateDto updateDto);
    Task<bool> Delete(int id);
    Task<ProductStockDto> CheckStock(int productId);
    Task<ProductValidationDto> ValidateProduct(int productId);
}