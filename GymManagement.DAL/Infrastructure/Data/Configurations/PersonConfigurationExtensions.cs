using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Data.Configurations;


public static class PersonConfigurationExtensions
{
    public static void ConfigurePersonProperties<TEntity>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : Person
    {
        builder.Property(x => x.Name)
            .HasColumnType("varchar(50)")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasColumnType("varchar(100)")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Phone)
            .HasColumnType("varchar(11)")
            .HasMaxLength(11)
            .IsRequired();

        builder.Property(x => x.DateOfBirth)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Gender)
            .IsRequired();

        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Phone).IsUnique();

        builder.OwnsOne(x => x.Address, address =>
        {
            address.Property(x => x.BuildingNumber)
                .HasColumnName("BuildingNumber")
                .IsRequired();

            address.Property(x => x.Street)
                .HasColumnName("Street")
                .IsRequired();

            address.Property(x => x.City)
                .HasColumnName("City")
                .IsRequired();
        });

        builder.Navigation(x => x.Address).IsRequired();
    }
}
