using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence.Configurations;

public class SystemConfiguration : IEntityTypeConfiguration<Domain.Entities.System>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.System> builder)
    {
        builder.ToTable("Systems");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Description)
            .HasMaxLength(1000);

        builder.Property(s => s.BaseUrl)
            .HasMaxLength(500);

        builder.Property(s => s.Environment)
            .HasMaxLength(50);

        builder.Property(s => s.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.Property(s => s.UpdatedAt);

        // Indexes
        builder.HasIndex(s => s.Name);
        builder.HasIndex(s => s.IsActive);

        // Relationships
        builder.HasMany(s => s.TestCases)
            .WithOne()
            .HasForeignKey(tc => tc.SystemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.PageObjects)
            .WithOne()
            .HasForeignKey(po => po.SystemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
