using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Data.Configurations;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.ToTable("Trainers", table =>
        {
            table.HasCheckConstraint(
                "CK_Trainers_Email_Format",
                "[Email] LIKE '%_@_%._%'");

            table.HasCheckConstraint(
                "CK_Trainers_EgyptianPhone",
                "LEN([Phone]) = 11 AND (" +
                "[Phone] LIKE '010[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR " +
                "[Phone] LIKE '011[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR " +
                "[Phone] LIKE '012[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR " +
                "[Phone] LIKE '015[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')");
        });

        builder.ConfigurePersonProperties();

        builder.Property(x => x.HireDate)
            .HasDefaultValueSql("GETDATE()")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Speciality)
            .IsRequired();
    }
}
