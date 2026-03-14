using DeliveryApp.Application.Dtos.Products;

namespace DeliveryApp.Application.Interfaces;

public interface IProductQueries
{
    Task<IEnumerable<ProductResponse>> GetAllAsync();
    Task<ProductResponse?> GetByIdAsync(int id);
}
