using Dapper;
using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Reflection;

namespace DeliveryApp.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    public ProductRepository(AppDbContext context) => _context = context;
    // Writes (EF Core) - Add / Update / Delete
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id).AsTask();
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _context.Products.FindAsync(id);
        if (existing != null)
        {
            _context.Products.Remove(existing);
        }
    }
}
