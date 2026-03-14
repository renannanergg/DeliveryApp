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
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly AppDbContext _context;
        public RestaurantRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Restaurant restaurant) => await _context.Restaurants.AddAsync(restaurant);
        public async Task UpdateAsync(Restaurant restaurant) => _context.Restaurants.Update(restaurant);
        public async Task<Restaurant?> GetByIdAsync(int id) => await _context.Restaurants.FindAsync(id);
        public async Task<IEnumerable<Restaurant>> GetAllAsync() => await _context.Restaurants.AsQueryable().AsNoTracking().ToListAsync();

        public async Task DeleteAsync(Restaurant restaurant) => _context.Restaurants.Remove(restaurant);
        
    }
}
