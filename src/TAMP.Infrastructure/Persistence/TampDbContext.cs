using Microsoft.EntityFrameworkCore;
using TAMP.Domain.Entities;

namespace TAMP.Infrastructure.Persistence;

/// <summary>
/// Entity Framework DbContext for TAMP.
/// Implements persistence adapter for the hexagonal architecture.
/// </summary>
public class TampDbContext : DbContext
{
    public TampDbContext(DbContextOptions<TampDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<Domain.Entities.System> Systems => Set<Domain.Entities.System>();
    public DbSet<TestCase> TestCases => Set<TestCase>();
    public DbSet<TestStep> TestSteps => Set<TestStep>();
    public DbSet<TestExecution> TestExecutions => Set<TestExecution>();
    public DbSet<StepResult> StepResults => Set<StepResult>();
    public DbSet<Evidence> Evidences => Set<Evidence>();
    public DbSet<PageObject> PageObjects => Set<PageObject>();
    public DbSet<Element> Elements => Set<Element>();
    public DbSet<SelectorStrategy> SelectorStrategies => Set<SelectorStrategy>();
    public DbSet<ActionType> ActionTypes => Set<ActionType>();
    public DbSet<TestScenario> TestScenarios => Set<TestScenario>();
    public DbSet<TestScenarioTestCase> TestScenarioTestCases => Set<TestScenarioTestCase>();
    public DbSet<TestScenarioExecution> TestScenarioExecutions => Set<TestScenarioExecution>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TampDbContext).Assembly);

        // Seed action types
        SeedActionTypes(modelBuilder);
    }

    private static void SeedActionTypes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActionType>().HasData(
            new { Id = 1, Code = "OPEN_BROWSER", Name = "Abrir Navegador", Description = "Abre o navegador e inicia a sessão" },
            new { Id = 2, Code = "NAVIGATE", Name = "Navegar", Description = "Navega para uma URL" },
            new { Id = 3, Code = "CLICK", Name = "Clicar", Description = "Clica em um elemento" },
            new { Id = 4, Code = "FILL", Name = "Preencher", Description = "Preenche um campo com texto" },
            new { Id = 5, Code = "SELECT", Name = "Selecionar", Description = "Seleciona uma opção de dropdown" },
            new { Id = 6, Code = "CHECK", Name = "Marcar", Description = "Marca um checkbox" },
            new { Id = 7, Code = "UNCHECK", Name = "Desmarcar", Description = "Desmarca um checkbox" },
            new { Id = 8, Code = "VERIFY_TEXT", Name = "Verificar Texto", Description = "Verifica se elemento contém texto" },
            new { Id = 9, Code = "VERIFY_VISIBLE", Name = "Verificar Visibilidade", Description = "Verifica se elemento está visível" },
            new { Id = 10, Code = "WAIT", Name = "Aguardar", Description = "Aguarda um tempo especificado" },
            new { Id = 11, Code = "UPLOAD_FILE", Name = "Enviar Arquivo", Description = "Faz upload de arquivo" },
            new { Id = 12, Code = "SWITCH_FRAME", Name = "Trocar Frame", Description = "Muda para um iframe" },
            new { Id = 13, Code = "CUSTOM", Name = "Script Customizado", Description = "Executa código C# personalizado" }
        );
    }

    /// <summary>
    /// Override SaveChanges to dispatch domain events.
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Dispatch domain events before saving
        // var domainEvents = ChangeTracker.Entries<Entity>()
        //     .SelectMany(e => e.Entity.DomainEvents)
        //     .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        // TODO: Publish domain events to MediatR or event bus

        return result;
    }
}
