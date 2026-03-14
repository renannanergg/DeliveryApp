using DeliveryApp.Application.Interfaces;
using DeliveryApp.Application.Dtos.Deliverers;
using MediatR;

namespace DeliveryApp.Application.UseCases.Deliverers.Queries.GetDelivererById;

public class GetDelivererByIdHandler : IRequestHandler<GetDelivererByIdQuery, DelivererResponse?>
{
    private readonly IDelivererQueries _queries;

    public GetDelivererByIdHandler(IDelivererQueries queries)
    {
        _queries = queries;
    }

    public async Task<DelivererResponse?> Handle(GetDelivererByIdQuery request, CancellationToken cancellationToken)
    {
        return await _queries.GetByIdAsync(request.Id);
    }
}
