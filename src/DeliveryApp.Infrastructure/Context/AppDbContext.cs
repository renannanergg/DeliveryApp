using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Infrastructure.Context;

public class AppDbContext : DbContext, IUnitOfWork
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<Deliverer> Deliverers { get; set; }
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Em vez de escrever toda a configuração aqui, dizemos para o EF buscar 
        // as classes que implementam IEntityTypeConfiguration no assembly atual.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Ou, se preferir ser explícito:
        // modelBuilder.ApplyConfiguration(new UserMapping());
        // modelBuilder.ApplyConfiguration(new RestaurantMapping());
        // modelBuilder.ApplyConfiguration(new DelivererMapping());
    }

    // SOBRESCREVENDO O SAVE: Isso automatiza as datas de auditoria da sua classe Entity
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Added)
            {
                // CreatedAt já é definido no construtor da Entity, 
                // mas podemos garantir aqui se preferir.
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Property("UpdatedAt").CurrentValue = DateTime.Now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    // Implementa IUnitOfWork do Domain
    public Task<int> CommitAsync(CancellationToken cancellationToken = default)
        => SaveChangesAsync(cancellationToken);
}
