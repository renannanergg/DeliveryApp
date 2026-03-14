using DeliveryApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DeliveryApp.Domain.Interfaces
{
    public interface IRestaurantRepository
    {
        Task AddAsync(Restaurant restaurant);
        Task UpdateAsync(Restaurant restaurant);
        Task<Restaurant?> GetByIdAsync(int id);
        Task<IEnumerable<Restaurant>> GetAllAsync();
        Task DeleteAsync(Restaurant restaurant);
    }
}
