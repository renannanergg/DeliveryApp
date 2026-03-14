namespace DeliveryApp.Application.Dtos.Products;

public record ProductResponse(int Id, string Name, string Description, decimal Price, int RestaurantId, bool IsActive);
