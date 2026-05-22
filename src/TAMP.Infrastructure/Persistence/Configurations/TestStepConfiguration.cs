using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence.Configurations;

public class TestStepConfiguration : IEntityTypeConfiguration<TestStep>
{
    public void Configure(EntityTypeBuilder<TestStep> builder)
    {
        builder.ToTable("TestSteps");

        builder.HasKey(ts => ts.Id);

        builder.Property(ts => ts.TestCaseId)
            .IsRequired();

        builder.Property(ts => ts.ActionTypeId)
            .IsRequired();

        builder.Property(ts => ts.SequenceOrder)
            .IsRequired();

        builder.Property(ts => ts.Parameters)
            .HasColumnType("nvarchar(max)"); // JSON data

        builder.Property(ts => ts.Description)
            .HasMaxLength(500);

        // Relationships
        builder.HasOne(ts => ts.ActionType)
            .WithMany()
            .HasForeignKey(ts => ts.ActionTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ts => ts.Element)
            .WithMany()
            .HasForeignKey(ts => ts.ElementId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        // Indexes
        builder.HasIndex(ts => new { ts.TestCaseId, ts.SequenceOrder });

        builder.Ignore(ts => ts.DomainEvents);
    }
}
