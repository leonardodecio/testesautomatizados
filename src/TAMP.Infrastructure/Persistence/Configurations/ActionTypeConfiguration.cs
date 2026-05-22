using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence.Configurations;

public class ActionTypeConfiguration : IEntityTypeConfiguration<ActionType>
{
    public void Configure(EntityTypeBuilder<ActionType> builder)
    {
        builder.ToTable("ActionTypes");

        builder.HasKey(at => at.Id);

        builder.Property(at => at.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(at => at.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(at => at.Description)
            .HasMaxLength(500);

        builder.HasIndex(at => at.Code)
            .IsUnique();

        builder.Ignore(at => at.DomainEvents);
    }
}
