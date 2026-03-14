using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.CollectOrder;

public record CollectOrderCommand(Guid OrderId) : IRequest<Unit>;