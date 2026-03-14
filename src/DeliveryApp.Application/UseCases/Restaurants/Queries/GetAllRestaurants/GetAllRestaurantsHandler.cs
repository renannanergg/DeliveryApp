using DeliveryApp.Application.Interfaces;
using DeliveryApp.Application.Dtos.Restaurants;
using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsHandler : IRequestHandler<GetAllRestaurantsQuery, IEnumerable<RestaurantResponse>>
{
    private readonly IRestaurantQueries _queries;

    public GetAllRestaurantsHandler(IRestaurantQueries queries)
    {
        _queries = queries;
    }

    public async Task<IEnumerable<RestaurantResponse>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        return await _queries.GetAllAsync();
    }
}
