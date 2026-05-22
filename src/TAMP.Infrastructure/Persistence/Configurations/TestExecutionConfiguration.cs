using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence.Configurations;

public class TestExecutionConfiguration : IEntityTypeConfiguration<TestExecution>
{
    public void Configure(EntityTypeBuilder<TestExecution> builder)
    {
        builder.ToTable("TestExecutions");

        builder.HasKey(te => te.Id);

        builder.Property(te => te.TestCaseId)
            .IsRequired();

        builder.Property(te => te.StartedAt)
            .IsRequired();

        builder.Property(te => te.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(te => te.ExecutionMode)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(te => te.BrowserType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(te => te.ErrorMessage)
            .HasMaxLength(2000);

        // Owned entities (StepResult is value object)
        builder.OwnsMany(te => te.StepResults, sr =>
        {
            sr.ToTable("StepResults");
            sr.WithOwner().HasForeignKey("TestExecutionId");
            sr.Property<int>("Id");
            sr.HasKey("Id");

            sr.Property(s => s.TestStepId).IsRequired();
            sr.Property(s => s.Status).IsRequired().HasConversion<string>();
            sr.Property(s => s.ExecutedAt).IsRequired();
            sr.Property(s => s.DurationMs).IsRequired();
            sr.Property(s => s.ErrorMessage).HasMaxLength(2000);
            sr.Property(s => s.StackTrace).HasMaxLength(4000);

            // Owned nested entity (Evidence)
            sr.OwnsMany(s => s.Evidences, ev =>
            {
                ev.ToTable("Evidences");
                ev.WithOwner().HasForeignKey("StepResultId");
                ev.Property<int>("Id");
                ev.HasKey("Id");

                ev.Property(e => e.Type).IsRequired().HasConversion<string>();
                ev.Property(e => e.FilePath).HasMaxLength(500);
                ev.Property(e => e.Base64Data).HasColumnType("nvarchar(max)");
                ev.Property(e => e.CapturedAt).IsRequired();
            });
        });

        // Indexes
        builder.HasIndex(te => te.TestCaseId);
        builder.HasIndex(te => te.StartedAt);
        builder.HasIndex(te => te.Status);

        builder.Ignore(te => te.DomainEvents);
    }
}
