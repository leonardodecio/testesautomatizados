using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;
using System.Text.Json;

namespace TAMP.Infrastructure.Data.Configurations;

public class TestScenarioExecutionConfiguration : IEntityTypeConfiguration<TestScenarioExecution>
{
    public void Configure(EntityTypeBuilder<TestScenarioExecution> builder)
    {
        builder.ToTable("TestScenarioExecutions");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.TestScenarioId)
            .IsRequired();

        builder.Property(e => e.Status)
            .IsRequired();

        builder.Property(e => e.StartedAt)
            .IsRequired(); // Required

        builder.Property(e => e.CompletedAt)
            .IsRequired(false); // Nullable

        builder.Property(e => e.ErrorMessage)
            .HasMaxLength(2000);

        // Store ExecutedTestCaseIds as JSON
        builder.Property(e => e.ExecutedTestCaseIds)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<int>>(v, (JsonSerializerOptions?)null) ?? new List<int>()
            )
            .HasColumnType("nvarchar(max)");

        // Relationship
        builder.HasOne<TestScenario>()
            .WithMany(s => s.Executions)
            .HasForeignKey(e => e.TestScenarioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(e => e.TestScenarioId);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.StartedAt);
    }
}
