namespace DeliveryApp.Application.Dtos.Users;

public record CreateUserRequest(
    string Name,
    string Email,
    string PhoneNumber,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string ZipCode,
    string Password);