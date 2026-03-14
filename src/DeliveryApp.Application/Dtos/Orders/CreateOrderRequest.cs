using DeliveryApp.Application.UseCases.Orders.Commands.CreateOrder;
using System.Collections.Generic;

namespace DeliveryApp.Application.Dtos.Orders;

public record CreateOrderRequest(int CustomerId, int RestaurantId, List<OrderItemInput> Items);
