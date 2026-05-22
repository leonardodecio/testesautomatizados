using System;
using System.Linq;
using TAMP.Domain.Entities;
using TAMP.Infrastructure.Adapters;
using TAMP.Domain.ValueObjects;

Console.WriteLine("=== Teste do Playwright Executor ===\n");

try
{
    // Criar executor e evidence collector
    var evidenceCollector = new FileSystemEvidenceCollector();
    var notificationService = new MockNotificationService();
    var executor = new PlaywrightTestExecutor(evidenceCollector, notificationService);
    
    // Criar um caso de teste simples
    var testCase = TestCase.Create(
        "Teste Playwright - Google",
        "Verificar se o Playwright abre o navegador e navega para o Google",
        1 // SystemId (Web)
    );
    
    Console.WriteLine($"✓ Caso de teste criado: {testCase.Name}");
    
    // Para testes sem banco, setamos o ID manualmente via reflection
    typeof(TAMP.Domain.Entities.Entity)
        .GetProperty("Id")!
        .SetValue(testCase, 999);
    
    Console.WriteLine($"  ID: {testCase.Id}");
    Console.WriteLine($"  Sistema: {testCase.SystemId}\n");
    
    // Adicionar steps (usando IDs dos ActionTypes do banco)
    // 13 = OPEN_BROWSER, 1 = NAVIGATE
    var step1 = TestStep.Create(
        testCase.Id,
        null, // elementId
        13, // OPEN_BROWSER
        "{\"browser\":\"chromium\",\"headless\":\"false\"}",
        "Abrir navegador Chrome"
    );
    
    // Setar ID do step1
    typeof(TAMP.Domain.Entities.Entity)
        .GetProperty("Id")!
        .SetValue(step1, 1);
    
    var step2 = TestStep.Create(
        testCase.Id,
        null,
        1, // NAVIGATE
        "{\"url\":\"https://www.google.com\"}",
        "Navegar para Google"
    );
    
    // Setar ID do step2
    typeof(TAMP.Domain.Entities.Entity)
        .GetProperty("Id")!
        .SetValue(step2, 2);
    
    testCase.AddStep(step1);
    testCase.AddStep(step2);
    
    Console.WriteLine($"✓ {testCase.Steps.Count} steps adicionados\n");
    
    int seq = 1;
    foreach (var step in testCase.Steps)
    {
        Console.WriteLine($"  [{seq++}] ActionTypeId={step.ActionTypeId}: {step.Description}");
    }
    
    Console.WriteLine("\n--- Iniciando execução ---");
    Console.WriteLine("Aguarde... O navegador será aberto!\n");
    
    // Executar o teste em modo HEADED (com interface visual)
    var execution = await executor.ExecuteAsync(testCase, ExecutionMode.Headed);
    
    Console.WriteLine("\n=== Resultado da Execução ===");
    Console.WriteLine($"Status: {execution.Status}");
    Console.WriteLine($"Modo: {execution.ExecutionMode}");
    Console.WriteLine($"Browser: {execution.BrowserType}");
    Console.WriteLine($"Início: {execution.StartedAt}");
    Console.WriteLine($"Fim: {execution.FinishedAt}");
    
    if (!string.IsNullOrEmpty(execution.ErrorMessage))
    {
        Console.WriteLine($"Erro: {execution.ErrorMessage}");
    }
    
    Console.WriteLine("\n=== Resultados por Step ===");
    foreach (var result in execution.StepResults)
    {
        var status = result.Status == TestStatus.Success ? "✓" : "✗";
        Console.WriteLine($"{status} [{result.Status}] StepId={result.TestStepId}");
        
        if (!string.IsNullOrEmpty(result.ErrorMessage))
        {
            Console.WriteLine($"    Erro: {result.ErrorMessage}");
        }
        
        if (result.Evidences.Count > 0)
        {
            Console.WriteLine($"    Evidências: {result.Evidences.Count}");
            foreach (var evidence in result.Evidences)
            {
                Console.WriteLine($"      - {evidence.Type}: {evidence.FilePath}");
            }
        }
    }
    
    Console.WriteLine($"\n✓ Teste executado com sucesso!");
    Console.WriteLine($"Total de evidências capturadas: {execution.StepResults.SelectMany(r => r.Evidences).Count()}");
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ Erro durante a execução:");
    Console.WriteLine($"  {ex.Message}");
    Console.WriteLine($"\nStack Trace:");
    Console.WriteLine(ex.StackTrace);
    Environment.Exit(1);
}

Console.WriteLine("\n=== Fim do Teste ===");
