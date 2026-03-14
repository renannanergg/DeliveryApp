using DeliveryApp.Domain.Enums;

namespace DeliveryApp.Application.Dtos.Deliverers;

public record UpdateDelivererRequest(VehicleType Vehicle, string VehiclePlate);
