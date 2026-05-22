using System;
using System.Threading.Tasks;
using TAMP.Domain.Entities;
using TAMP.Infrastructure.Adapters;
using TAMP.Domain.ValueObjects;

namespace TAMP.Tests;

/// <summary>
/// Teste manual para verificar o PlaywrightTestExecutor
/// Execute este arquivo com: dotnet run
/// </summary>
public class TestPlaywrightExecutor
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("=== Teste do Playwright Executor ===\n");
        
        try
        {
            // Criar executor e evidence collector
            var evidenceCollector = new FileSystemEvidenceCollector("./evidence");
            var executor = new PlaywrightTestExecutor(evidenceCollector);
            
            // Criar um caso de teste simples
            var testCase = TestCase.Create(
                "Teste Playwright - Google",
                "Verificar se o Playwright abre o navegador e navega para o Google",
                "WEB",
                true
            );
            
            Console.WriteLine($"✓ Caso de teste criado: {testCase.Name}");
            Console.WriteLine($"  ID: {testCase.Id}");
            Console.WriteLine($"  Sistema: {testCase.SystemId}\n");
            
            // Criar ActionTypes
            var openBrowserAction = ActionType.Create("OPEN_BROWSER", "Abre um navegador", "{\"browser\":\"chromium\",\"headless\":\"false\"}");
            var navigateAction = ActionType.Create("NAVIGATE", "Navega para uma URL", "{\"url\":\"string\"}");
            
            // Adicionar steps
            testCase.AddStep(
                openBrowserAction,
                1,
                "Abrir navegador Chrome",
                "{\"browser\":\"chromium\",\"headless\":\"false\"}"
            );
            
            testCase.AddStep(
                navigateAction,
                2,
                "Navegar para Google",
                "{\"url\":\"https://www.google.com\"}"
            );
            
            Console.WriteLine($"✓ {testCase.Steps.Count} steps adicionados\n");
            
            foreach (var step in testCase.Steps)
            {
                Console.WriteLine($"  [{step.Sequence}] {step.ActionType.Name}: {step.Description}");
            }
            
            Console.WriteLine("\n--- Iniciando execução ---");
            Console.WriteLine("Aguarde... O navegador será aberto!\n");
            
            // Executar o teste em modo HEADED (com interface visual)
            var execution = await executor.ExecuteAsync(testCase, ExecutionMode.Headed);
            
            Console.WriteLine("\n=== Resultado da Execução ===");
            Console.WriteLine($"Status: {execution.Status}");
            Console.WriteLine($"Início: {execution.StartTime}");
            Console.WriteLine($"Fim: {execution.EndTime}");
            Console.WriteLine($"Duração: {execution.EndTime - execution.StartTime}");
            
            Console.WriteLine("\n=== Resultados por Step ===");
            foreach (var result in execution.Results)
            {
                var status = result.Status == TestStatus.Success ? "✓" : "✗";
                Console.WriteLine($"{status} [{result.Status}] {result.StepDescription}");
                
                if (!string.IsNullOrEmpty(result.Error))
                {
                    Console.WriteLine($"    Erro: {result.Error}");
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
            Console.WriteLine($"Total de evidências capturadas: {execution.Results.SelectMany(r => r.Evidences).Count()}");
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✗ Erro durante a execução:");
            Console.WriteLine($"  {ex.Message}");
            Console.WriteLine($"\nStack Trace:");
            Console.WriteLine(ex.StackTrace);
            return;
        }
        
        Console.WriteLine("\n=== Fim do Teste ===");
    }
}
