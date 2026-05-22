using Microsoft.EntityFrameworkCore;
using TAMP.Infrastructure.Persistence;

Console.WriteLine("=== Aplicando Migrations ao Banco de Dados ===\n");

try
{
    // Connection string direta
    var connectionString = "Server=localhost\\SQLEXPRESS;Database=TAMP;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
    Console.WriteLine($"Connection String: {connectionString}\n");

    // Criar DbContext
    var optionsBuilder = new DbContextOptionsBuilder<TampDbContext>();
    optionsBuilder.UseSqlServer(connectionString);

    using var context = new TampDbContext(optionsBuilder.Options);

    Console.WriteLine("Verificando conexão com o banco...");
    var canConnect = await context.Database.CanConnectAsync();
    Console.WriteLine($"Conexão: {(canConnect ? "✓ OK" : "✗ FALHOU")}\n");

    Console.WriteLine("Aplicando migrations...");
    var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
    
    if (pendingMigrations.Any())
    {
        Console.WriteLine($"Migrations pendentes: {pendingMigrations.Count()}");
        foreach (var migration in pendingMigrations)
        {
            Console.WriteLine($"  - {migration}");
        }
        
        await context.Database.MigrateAsync();
        Console.WriteLine("\n✓ Migrations aplicadas com sucesso!\n");
    }
    else
    {
        Console.WriteLine("Nenhuma migration pendente.\n");
    }

    // Verificar migrations aplicadas
    var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
    Console.WriteLine($"Migrations aplicadas no banco: {appliedMigrations.Count()}");
    foreach (var migration in appliedMigrations)
    {
        Console.WriteLine($"  ✓ {migration}");
    }

    // Verificar tabelas criadas
    Console.WriteLine("\nVerificando tabelas no banco...");
    var tables = await context.Database.SqlQueryRaw<string>(
        "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'"
    ).ToListAsync();
    
    Console.WriteLine($"Tabelas encontradas: {tables.Count}");
    foreach (var table in tables)
    {
        Console.WriteLine($"  - {table}");
    }

    Console.WriteLine("\n=== Processo Concluído com Sucesso ===");
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ Erro ao aplicar migrations:");
    Console.WriteLine($"  {ex.Message}");
    Console.WriteLine($"\nStack Trace:");
    Console.WriteLine(ex.StackTrace);
    
    if (ex.InnerException != null)
    {
        Console.WriteLine($"\nInner Exception:");
        Console.WriteLine($"  {ex.InnerException.Message}");
    }
    
    Environment.Exit(1);
}
