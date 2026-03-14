using MediatR;
using DeliveryApp.Domain.Enums;

namespace DeliveryApp.Application.UseCases.Orders.Queries.GetAllOrders;

public record GetAllOrdersQuery(Guid? RestaurantId, int? DelivererId, OrderStatus? Status, int Page = 1, int PageSize = 10) : IRequest<IEnumerable<DeliveryApp.Application.Dtos.Orders.OrderResponse>>;
