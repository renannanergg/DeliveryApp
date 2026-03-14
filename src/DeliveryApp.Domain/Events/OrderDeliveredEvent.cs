namespace DeliveryApp.Domain.Events;

public record OrderDeliveredEvent(Guid OrderId, DateTime DeliveredAt);