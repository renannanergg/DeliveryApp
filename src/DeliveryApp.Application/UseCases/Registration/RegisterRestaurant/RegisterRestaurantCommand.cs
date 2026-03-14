using MediatR;

namespace DeliveryApp.Application.UseCases.Registration.RegisterRestaurant;

public record RegisterRestaurantCommand(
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
    string CuisineType) : IRequest<Unit>;
