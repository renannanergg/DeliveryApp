using DeliveryApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace DeliveryApp.Domain.Interfaces;
public interface IDelivererRepository
{
    Task AddAsync(Deliverer deliverer);
    Task UpdateAsync(Deliverer deliverer);
    Task<Deliverer?> GetByIdAsync(int id);
    Task<IEnumerable<Deliverer>> GetAllAsync();
    Task DeleteAsync(Deliverer deliverer);
}