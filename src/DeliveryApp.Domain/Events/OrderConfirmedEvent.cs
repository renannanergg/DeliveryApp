namespace DeliveryApp.Domain.Events;

public record OrderConfirmedEvent(Guid OrderId, DateTime ConfirmedAt);