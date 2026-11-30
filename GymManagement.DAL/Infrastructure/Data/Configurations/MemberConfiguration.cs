using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members", table =>
        {
            table.HasCheckConstraint(
                "CK_Members_Email_Format",
                "[Email] LIKE '%_@_%._%'");

            table.HasCheckConstraint(
                "CK_Members_EgyptianPhone",
                "LEN([Phone]) = 11 AND (" +
                "[Phone] LIKE '010[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR " +
                "[Phone] LIKE '011[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR " +
                "[Phone] LIKE '012[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]' OR " +
                "[Phone] LIKE '015[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')");
        });

        builder.ConfigurePersonProperties();

        builder.Property(x => x.JoinDate)
            .HasDefaultValueSql("GETDATE()")
            .ValueGeneratedOnAdd();

        // Photo is nullable because the document does not state that it is mandatory.
    }
}
