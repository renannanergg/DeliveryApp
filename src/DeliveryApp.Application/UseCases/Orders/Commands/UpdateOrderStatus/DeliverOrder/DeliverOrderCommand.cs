using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.DeliverOrder;

public record DeliverOrderCommand(Guid OrderId) : IRequest<Unit>;