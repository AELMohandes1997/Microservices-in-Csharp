namespace OrderService.Clients;

public interface IProductApiClient
{
    Task<bool> ValidateProduct(int productId);
    Task<int> CheckStock(int productId);
    Task<decimal> GetProductPrice(int productId);
}