using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ReadyOrder;

public record ReadyOrderCommand(string Id) : IRequest<Unit>;
