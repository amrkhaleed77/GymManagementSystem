using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("Plans", table =>
        {
            table.HasCheckConstraint(
                "CK_Plans_DurationDays",
                "[DurationDays] >= 1 AND [DurationDays] <= 365");
        });

        builder.Property(x => x.Name).IsRequired();
        builder.Property(x => x.Description).IsRequired();
        builder.Property(x => x.DurationDays).IsRequired();
        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
    }
}
