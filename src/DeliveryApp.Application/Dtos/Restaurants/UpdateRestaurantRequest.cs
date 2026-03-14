namespace DeliveryApp.Application.Dtos.Restaurants;

public record UpdateRestaurantRequest(
    string BusinessName,
    string CuisineType,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string ZipCode);
