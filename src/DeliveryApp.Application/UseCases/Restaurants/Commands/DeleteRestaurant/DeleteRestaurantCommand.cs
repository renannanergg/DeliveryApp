using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Commands.DeleteRestaurant;

public record DeleteRestaurantCommand(int Id) : IRequest<Unit>;