using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryApp.Infrastructure.Mappings;

public class UserMapping : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        // O Id vem da classe base Entity
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(150);

        // Configuração do Value Object Email com conversão
        builder.Property(u => u.Email)
            .HasConversion(
                v => v.Address,
                v => new Email(v))
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        // Mapeamento do Value Object Address (Owned Type)
        builder.OwnsOne(u => u.Address, a =>
        {
            a.Property(p => p.Street).HasColumnName("Street").HasMaxLength(150).IsRequired();
            a.Property(p => p.Number).HasColumnName("Number").HasMaxLength(20).IsRequired();
            a.Property(p => p.Neighborhood).HasColumnName("Neighborhood").HasMaxLength(100);
            a.Property(p => p.City).HasColumnName("City").HasMaxLength(100).IsRequired();
            a.Property(p => p.ZipCode).HasColumnName("ZipCode").HasMaxLength(15).IsRequired();
        });

        builder.Property(u => u.PasswordHash)
            .IsRequired();

        // Configuração das propriedades de auditoria da classe Entity
        builder.Property(u => u.CreatedAt).IsRequired();
        builder.Property(u => u.UpdatedAt);
    }
}