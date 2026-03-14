namespace DeliveryApp.Application.Dtos.Restaurants;

public record RestaurantResponse(
    int Id,
    string BusinessName,
    string CNPJ,
    string CuisineType,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string ZipCode,
    int UserId);
