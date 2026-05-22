using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Data.Configurations;

public class TestScenarioTestCaseConfiguration : IEntityTypeConfiguration<TestScenarioTestCase>
{
    public void Configure(EntityTypeBuilder<TestScenarioTestCase> builder)
    {
        builder.ToTable("TestScenarioTestCases");

        builder.HasKey(stc => stc.Id);

        builder.Property(stc => stc.TestScenarioId)
            .IsRequired();

        builder.Property(stc => stc.TestCaseId)
            .IsRequired();

        builder.Property(stc => stc.ExecutionOrder)
            .IsRequired();

        builder.Property(stc => stc.CreatedAt)
            .IsRequired();

        // Relationships
        builder.HasOne(stc => stc.TestScenario)
            .WithMany(s => s.TestCases)
            .HasForeignKey(stc => stc.TestScenarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(stc => stc.TestCase)
            .WithMany()
            .HasForeignKey(stc => stc.TestCaseId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete of test cases

        // Unique constraint
        builder.HasIndex(stc => new { stc.TestScenarioId, stc.TestCaseId })
            .IsUnique();

        // Indexes
        builder.HasIndex(stc => stc.ExecutionOrder);
    }
}
