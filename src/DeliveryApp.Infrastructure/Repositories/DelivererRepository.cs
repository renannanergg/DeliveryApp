using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryApp.Infrastructure.Repositories
{
    public class DelivererRepository : IDelivererRepository
    {
        private readonly AppDbContext _context;
        public DelivererRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Deliverer deliverer) => await _context.Deliverers.AddAsync(deliverer);
        public async Task UpdateAsync(Deliverer deliverer) => _context.Deliverers.Update(deliverer);
        public async Task<Deliverer?> GetByIdAsync(int id)
        {
            return await _context.Deliverers
                .Include(d => d.User) 
                .FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<IEnumerable<Deliverer>> GetAllAsync() => await _context.Deliverers.AsQueryable().AsNoTracking().ToListAsync();
        public async Task DeleteAsync(Deliverer deliverer) => _context.Deliverers.Remove(deliverer);
       
    }
}
