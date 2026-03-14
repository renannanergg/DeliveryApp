using DeliveryApp.Domain.Entities;
using System.Collections.Generic;

namespace DeliveryApp.Application.Dtos.Orders;

public record OrderResponse
{
    public string Id { get; init; } = default!;
    public int CustomerId { get; init; }
    public string CustomerName { get; init; } = default!;
    public int TotalItems { get; init; }
    public decimal TotalValue { get; init; }
    public string Status { get; init; } = default!;
    public List<OrderItem> Items { get; init; } = new();
}