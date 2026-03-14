using DeliveryApp.Application.Dtos.Deliverers;
using MediatR;

namespace DeliveryApp.Application.UseCases.Deliverers.Queries.GetAllDeliverers;

public record GetAllDeliverersQuery() : IRequest<IEnumerable<DelivererResponse>>;
