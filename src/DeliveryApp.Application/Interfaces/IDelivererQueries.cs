using DeliveryApp.Application.Dtos.Deliverers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DeliveryApp.Application.Interfaces;

public interface IDelivererQueries
{
    Task<IEnumerable<DelivererResponse>> GetAllAsync();
    Task<DelivererResponse?> GetByIdAsync(int id);
}
