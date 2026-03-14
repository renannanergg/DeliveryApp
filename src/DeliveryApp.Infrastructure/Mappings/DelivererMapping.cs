using DeliveryApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryApp.Infrastructure.Mappings;

public class DelivererMapping : IEntityTypeConfiguration<Deliverer>
{
    public void Configure(EntityTypeBuilder<Deliverer> builder)
    {
        builder.ToTable("Deliverers");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.VehiclePlate)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(d => d.Vehicle)
            .IsRequired(); // O Enum é salvo como INT por padrão

        // Configuração da FK para User
        builder.HasOne(d => d.User)
            .WithOne()
            .HasForeignKey<Deliverer>(d => d.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}