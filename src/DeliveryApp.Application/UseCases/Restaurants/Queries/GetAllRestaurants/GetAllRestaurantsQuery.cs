using DeliveryApp.Application.Dtos.Restaurants;
using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Queries.GetAllRestaurants;

public record GetAllRestaurantsQuery() : IRequest<IEnumerable<RestaurantResponse>>;
