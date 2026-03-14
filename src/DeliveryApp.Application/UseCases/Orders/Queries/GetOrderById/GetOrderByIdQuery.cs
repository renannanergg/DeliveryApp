using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(string Id) : IRequest<DeliveryApp.Application.Dtos.Orders.OrderResponse>;
