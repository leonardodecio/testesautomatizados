using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence.Configurations;

public class ElementConfiguration : IEntityTypeConfiguration<Element>
{
    public void Configure(EntityTypeBuilder<Element> builder)
    {
        builder.ToTable("Elements");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.PageObjectId)
            .IsRequired();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.ElementType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Description)
            .HasMaxLength(500);

        builder.HasMany(e => e.Strategies)
            .WithOne()
            .HasForeignKey("ElementId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.PageObjectId);

        builder.Ignore(e => e.DomainEvents);
    }
}
