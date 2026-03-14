using DeliveryApp.Application.Dtos.Deliverers;
using MediatR;

namespace DeliveryApp.Application.UseCases.Deliverers.Queries.GetDelivererById;

public record GetDelivererByIdQuery(int Id) : IRequest<DelivererResponse?>;
