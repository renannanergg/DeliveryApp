using MediatR;
using DeliveryApp.Domain.Enums;

namespace DeliveryApp.Application.UseCases.Deliverers.Commands.UpdateDeliverer;

public record UpdateDelivererCommand(
    int Id,
    VehicleType? Vehicle,
    string? VehiclePlate) : IRequest<Unit>;
