using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ConfirmOrder;

public record ConfirmOrderCommand(string Id) : IRequest<Unit>;
