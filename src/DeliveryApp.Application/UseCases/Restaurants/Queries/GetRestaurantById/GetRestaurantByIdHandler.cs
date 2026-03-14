using DeliveryApp.Application.Interfaces;
using DeliveryApp.Application.Dtos.Restaurants;
using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantResponse?>
{
    private readonly IRestaurantQueries _queries;

    public GetRestaurantByIdHandler(IRestaurantQueries queries)
    {
        _queries = queries;
    }

    public async Task<RestaurantResponse?> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        return await _queries.GetByIdAsync(request.Id);
    }
}
