using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Commands.CreateRestaurant;

public record CreateRestaurantCommand(
    string BusinessName,
    string CNPJ,
    string CuisineType,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string ZipCode,
    int UserId) : IRequest<Unit>;
