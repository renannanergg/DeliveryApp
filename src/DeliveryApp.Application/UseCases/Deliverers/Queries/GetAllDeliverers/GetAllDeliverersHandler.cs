using DeliveryApp.Application.Interfaces;
using DeliveryApp.Application.Dtos.Deliverers;
using MediatR;

namespace DeliveryApp.Application.UseCases.Deliverers.Queries.GetAllDeliverers;

public class GetAllDeliverersHandler : IRequestHandler<GetAllDeliverersQuery, IEnumerable<DelivererResponse>>
{
    private readonly IDelivererQueries _queries;

    public GetAllDeliverersHandler(IDelivererQueries queries)
    {
        _queries = queries;
    }

    public async Task<IEnumerable<DelivererResponse>> Handle(GetAllDeliverersQuery request, CancellationToken cancellationToken)
    {
        return await _queries.GetAllAsync();
    }
}
