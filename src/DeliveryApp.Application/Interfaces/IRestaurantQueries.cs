using DeliveryApp.Application.Dtos.Restaurants;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DeliveryApp.Application.Interfaces;

public interface IRestaurantQueries
{
    Task<IEnumerable<RestaurantResponse>> GetAllAsync();
    Task<RestaurantResponse?> GetByIdAsync(int id);
}
