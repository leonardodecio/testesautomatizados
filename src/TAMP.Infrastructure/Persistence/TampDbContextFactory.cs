using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TAMP.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for EF Core migrations.
/// Allows 'dotnet ef' commands to work without requiring a fully configured DI container.
/// </summary>
public class TampDbContextFactory : IDesignTimeDbContextFactory<TampDbContext>
{
    public TampDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TampDbContext>();
        
        // Use LocalDB connection string for design-time operations
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=TAMP;Trusted_Connection=True;MultipleActiveResultSets=true"
        );

        return new TampDbContext(optionsBuilder.Options);
    }
}
