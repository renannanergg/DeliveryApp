namespace DeliveryApp.Application.Dtos.Restaurants;

public record CreateRestaurantRequest(
    string Name,          
    string Email,         
    string Password,      
    string PhoneNumber,   
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string ZipCode,
    string BusinessName,
    string CNPJ,
    string CuisineType);