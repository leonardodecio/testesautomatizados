using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence.Configurations;

public class PageObjectConfiguration : IEntityTypeConfiguration<PageObject>
{
    public void Configure(EntityTypeBuilder<PageObject> builder)
    {
        builder.ToTable("PageObjects");

        builder.HasKey(po => po.Id);

        builder.Property(po => po.SystemId)
            .IsRequired();

        builder.Property(po => po.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(po => po.Description)
            .HasMaxLength(500);

        builder.Property(po => po.UrlPattern)
            .HasMaxLength(500);

        builder.HasMany(po => po.Elements)
            .WithOne()
            .HasForeignKey("PageObjectId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(po => po.SystemId);
        builder.HasIndex(po => po.Name);

        builder.Ignore(po => po.DomainEvents);
    }
}
