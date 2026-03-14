namespace DeliveryApp.Domain.Events;

public record OrderCreatedEvent(
    Guid OrderId,
    int CustomerId,
    decimal TotalAmount,
    DateTime CreatedAt
);