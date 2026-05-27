using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for TestCase aggregate root.
/// </summary>
public class TestCaseConfiguration : IEntityTypeConfiguration<TestCase>
{
    public void Configure(EntityTypeBuilder<TestCase> builder)
    {
        builder.ToTable("TestCases");

        builder.HasKey(tc => tc.Id);

        builder.Property(tc => tc.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(tc => tc.Description)
            .HasMaxLength(1000);

        builder.Property(tc => tc.SystemId)
            .IsRequired();

        builder.Property(tc => tc.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(tc => tc.IsHeadless)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(tc => tc.TestType)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue("UI");

        builder.Property(tc => tc.CreatedAt)
            .IsRequired();

        builder.Property(tc => tc.UpdatedAt);

        // Relationships
        builder.HasMany(tc => tc.Steps)
            .WithOne()
            .HasForeignKey("TestCaseId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(tc => tc.Executions)
            .WithOne()
            .HasForeignKey("TestCaseId")
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(tc => tc.SystemId);
        builder.HasIndex(tc => tc.IsActive);
        builder.HasIndex(tc => tc.CreatedAt);

        // Ignore domain events (transient only)
        builder.Ignore(tc => tc.DomainEvents);
    }
}
