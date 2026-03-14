using MediatR;
using System.Collections.Generic;
using DeliveryApp.Domain.Entities;

namespace DeliveryApp.Application.UseCases.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    int CustomerId,
    int RestaurantId,
    List<OrderItemInput> Items
) : IRequest<Guid>;
