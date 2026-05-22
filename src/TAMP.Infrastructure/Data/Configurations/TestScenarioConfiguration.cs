using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Data.Configurations;

public class TestScenarioConfiguration : IEntityTypeConfiguration<TestScenario>
{
    public void Configure(EntityTypeBuilder<TestScenario> builder)
    {
        builder.ToTable("TestScenarios");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Description)
            .HasMaxLength(1000);

        builder.Property(s => s.SystemId)
            .IsRequired();

        builder.Property(s => s.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.Property(s => s.UpdatedAt)
            .IsRequired(false); // Nullable

        // Relationships
        builder.HasMany(s => s.TestCases)
            .WithOne(stc => stc.TestScenario)
            .HasForeignKey(stc => stc.TestScenarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Executions)
            .WithOne()
            .HasForeignKey(e => e.TestScenarioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(s => s.SystemId);
        builder.HasIndex(s => s.IsActive);
        builder.HasIndex(s => s.CreatedAt);
    }
}
