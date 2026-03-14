namespace DeliveryApp.Application.Dtos.Products;

public record CreateProductRequest(string Name, string Description, decimal Price, int RestaurantId);
