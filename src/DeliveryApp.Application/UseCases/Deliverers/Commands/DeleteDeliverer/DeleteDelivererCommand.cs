using MediatR;

namespace DeliveryApp.Application.UseCases.Deliverers.Commands.DeleteDeliverer;

public record DeleteDelivererCommand(int Id) : IRequest<Unit>;