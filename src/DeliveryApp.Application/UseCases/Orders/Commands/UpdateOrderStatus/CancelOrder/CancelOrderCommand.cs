using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.CancelOrder;

public record CancelOrderCommand(string Id) : IRequest<Unit>;
