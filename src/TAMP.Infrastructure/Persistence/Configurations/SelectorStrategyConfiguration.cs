using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence.Configurations;

public class SelectorStrategyConfiguration : IEntityTypeConfiguration<SelectorStrategy>
{
    public void Configure(EntityTypeBuilder<SelectorStrategy> builder)
    {
        builder.ToTable("SelectorStrategies");

        builder.HasKey(ss => ss.Id);

        builder.Property(ss => ss.ElementId)
            .IsRequired();

        builder.Property(ss => ss.Type)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(ss => ss.Value)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(ss => ss.Priority)
            .IsRequired();

        builder.HasIndex(ss => new { ss.ElementId, ss.Priority });

        builder.Ignore(ss => ss.DomainEvents);
    }
}
