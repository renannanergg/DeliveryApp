using DeliveryApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryApp.Infrastructure.Mappings;

public class RestaurantMapping : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.ToTable("Restaurants");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.BusinessName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.CNPJ)
            .IsRequired()
            .HasMaxLength(18);

        builder.Property(r => r.CuisineType)
            .IsRequired()
            .HasMaxLength(50);

        // Mapeamento do Value Object Address (Owned Type)
        builder.OwnsOne(r => r.Address, a =>
        {
            a.Property(p => p.Street).HasColumnName("Street").HasMaxLength(150);
            a.Property(p => p.Number).HasColumnName("Number").HasMaxLength(20);
            a.Property(p => p.Neighborhood).HasColumnName("Neighborhood").HasMaxLength(100);
            a.Property(p => p.City).HasColumnName("City").HasMaxLength(100);
            a.Property(p => p.ZipCode).HasColumnName("ZipCode").HasMaxLength(20);
        });

        // Configuração da FK para User
        builder.HasOne(r => r.User)
            .WithOne()
            .HasForeignKey<Restaurant>(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict); // Evita deletar o User se o Restaurante for deletado
    }
}