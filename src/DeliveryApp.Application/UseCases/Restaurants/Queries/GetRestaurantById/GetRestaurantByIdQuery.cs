using DeliveryApp.Application.Dtos.Restaurants;
using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Queries.GetRestaurantById;

public record GetRestaurantByIdQuery(int Id) : IRequest<RestaurantResponse?>;
