namespace OrderService.Clients;

public class HttpProductApiClient : IProductApiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _productServiceBaseUrl;
    private readonly ILogger<HttpProductApiClient> _logger;

    public HttpProductApiClient(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<HttpProductApiClient> logger)
    {
        _httpClient = httpClient;
        _productServiceBaseUrl = configuration["ProductService:BaseUrl"]!;
        _logger = logger;
    }

    public async Task<bool> ValidateProduct(int productId)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"{_productServiceBaseUrl}/api/products/validate", 
                productId)
                .ConfigureAwait(false);
            
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<bool>()
                .ConfigureAwait(false);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error validating product {productId}");
            return false;
        }
    }

    public async Task<int> CheckStock(int productId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"{_productServiceBaseUrl}/api/products/{productId}/stock")
                .ConfigureAwait(false);
            
            response.EnsureSuccessStatusCode();
            var stock = await response.Content.ReadFromJsonAsync<ProductStockDto>()
                .ConfigureAwait(false);
            return stock?.AvailableQuantity ?? 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error checking stock for product {productId}");
            return 0;
        }
    }

    public async Task<decimal> GetProductPrice(int productId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"{_productServiceBaseUrl}/api/products/{productId}")
                .ConfigureAwait(false);
            
            response.EnsureSuccessStatusCode();
            var product = await response.Content.ReadFromJsonAsync<ProductGenericDto>()
                .ConfigureAwait(false);
            return product?.Price ?? 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting price for product {productId}");
            return 0;
        }
    }

    private record ProductStockDto(int ProductId, int AvailableQuantity);
    private record ProductGenericDto(int Id, string Name, decimal Price, int QuantityInStock,
        DateTime CreatedAt, DateTime? UpdatedAt);
}