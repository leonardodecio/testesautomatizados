using Microsoft.EntityFrameworkCore;
using Serilog;
using TAMP.Infrastructure.Persistence;
using TAMP.Application.Ports.Output;
using TAMP.Infrastructure.Repositories;
using TAMP.Application.UseCases;
using TAMP.Infrastructure.Adapters;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/tamp-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting TAMP Web API");

    var builder = WebApplication.CreateBuilder(args);

    // Add Serilog
    builder.Host.UseSerilog();

    // Add services to the container
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "TAMP API",
            Version = "v1",
            Description = "Test Automation Management Platform - REST API"
        });
    });

    // Add SignalR for real-time notifications
    builder.Services.AddSignalR();

    // Add DbContext
    builder.Services.AddDbContext<TampDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlOptions => sqlOptions.EnableRetryOnFailure()
        ));

    // Add CORS
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.WithOrigins("http://localhost:3000", "http://localhost:5173", "http://localhost:5174") // React/Vite dev servers
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
    });

    // ===== DEPENDENCY INJECTION CONFIGURATION =====
    // Following Hexagonal Architecture: Ports & Adapters

    // Register Repositories (Secondary Adapters - Output)
    builder.Services.AddScoped<ITestRepository, TestRepository>();
    builder.Services.AddScoped<IPageObjectRepository, PageObjectRepository>();
    builder.Services.AddScoped<ITestScenarioRepository, TestScenarioRepository>();

    // Register Real Adapters (Production)
    // Registros com chave: resolvidos por TestCase.TestType em ExecuteTestUseCase
    builder.Services.AddKeyedScoped<ITestExecutor, PlaywrightTestExecutor>("UI");
    builder.Services.AddKeyedScoped<ITestExecutor, ApiTestExecutor>("API");
    // Registro sem chave: compatibilidade com ExecuteTestScenarioUseCase e demais pontos que injetam ITestExecutor diretamente
    builder.Services.AddScoped<ITestExecutor, PlaywrightTestExecutor>();
    builder.Services.AddScoped<IEvidenceCollector, FileSystemEvidenceCollector>();
    builder.Services.AddScoped<INotificationService, MockNotificationService>(); // TODO: Replace with SignalR

    // Register Use Cases (Primary Ports - Input / Application Services)
    builder.Services.AddScoped<CreateTestCaseUseCase>();
    builder.Services.AddScoped<AddTestStepUseCase>();
    builder.Services.AddScoped<UpdateTestStepUseCase>();
    builder.Services.AddScoped<DeleteTestStepUseCase>();
    builder.Services.AddScoped<ExecuteTestUseCase>();
    builder.Services.AddScoped<GetTestCasesUseCase>();
    builder.Services.AddScoped<ManagePageObjectsUseCase>();
    builder.Services.AddScoped<CreateTestScenarioUseCase>();
    builder.Services.AddScoped<GetTestScenariosUseCase>();
    builder.Services.AddScoped<AddTestCaseToScenarioUseCase>();
    builder.Services.AddScoped<ExecuteTestScenarioUseCase>();

    // TODO: Replace mock adapters with real implementations:
    // builder.Services.AddScoped<ITestExecutor, PlaywrightTestExecutor>();
    // builder.Services.AddScoped<IEvidenceCollector, FileSystemEvidenceCollector>();
    // builder.Services.AddScoped<INotificationService, SignalRNotificationService>();
    // TODO: Add Hangfire for background jobs
    // TODO: Add MediatR for CQRS

    var app = builder.Build();

    // Configure the HTTP request pipeline
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TAMP API v1");
        c.RoutePrefix = "swagger"; // Swagger disponível em /swagger
    });

    app.UseSerilogRequestLogging();

    app.UseHttpsRedirection();

    app.UseCors();

    app.UseAuthorization();

    app.MapControllers();

    // TODO: Map SignalR hubs
    // app.MapHub<TestExecutionHub>("/hubs/test-execution");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
