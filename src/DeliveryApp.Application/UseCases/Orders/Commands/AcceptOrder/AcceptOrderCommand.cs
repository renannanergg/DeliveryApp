using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Commands.AcceptOrder;

public record AcceptOrderCommand(Guid OrderId, int DelivererId) : IRequest<Unit>;