using MediatR;
using DeliveryApp.Domain.Enums;

namespace DeliveryApp.Application.UseCases.Deliverers.Commands.CreateDeliverer;

public record CreateDelivererCommand(
    VehicleType Vehicle,
    string VehiclePlate,
    int UserId) : IRequest<int>;
