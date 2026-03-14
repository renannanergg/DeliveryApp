using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Commands.UpdateRestaurant;

public record UpdateRestaurantCommand(
    int Id,
    string? BusinessName,
    string? CuisineType,
    string? Street,
    string? Number,
    string? Neighborhood,
    string? City,
    string? ZipCode
 ) : IRequest<Unit>;
