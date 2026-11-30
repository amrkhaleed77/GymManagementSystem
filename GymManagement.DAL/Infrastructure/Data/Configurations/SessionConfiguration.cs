using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("Sessions", table =>
        {
            table.HasCheckConstraint(
                "CK_Sessions_Capacity",
                "[Capacity] >= 1 AND [Capacity] <= 25");

            table.HasCheckConstraint(
                "CK_Sessions_EndDateAfterStartDate",
                "[EndDate] > [StartDate]");
        });

        builder.Property(x => x.Description).IsRequired();
        builder.Property(x => x.Capacity).IsRequired();
        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired();

        builder.HasOne(x => x.Trainer)
            .WithMany(x => x.Sessions)
            .HasForeignKey(x => x.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
