# Script para testar o Playwright Executor
# Este script cria um caso de teste simples e o executa

$apiUrl = "http://localhost:5000/api"

Write-Host "=== Testando Playwright Executor ===" -ForegroundColor Cyan

# 1. Criar um caso de teste
Write-Host "`n[1/4] Criando caso de teste..." -ForegroundColor Yellow
$createTestBody = @{
    name = "Teste Playwright - Google Search"
    description = "Teste simples para verificar se o Playwright está funcionando"
    systemId = "WEB"
    isActive = $true
} | ConvertTo-Json

$testCase = Invoke-RestMethod -Uri "$apiUrl/testcases" -Method Post -Body $createTestBody -ContentType "application/json"
Write-Host "✓ Caso de teste criado: $($testCase.name) (ID: $($testCase.id))" -ForegroundColor Green

# 2. Adicionar step OPEN_BROWSER
Write-Host "`n[2/4] Adicionando step OPEN_BROWSER..." -ForegroundColor Yellow
$openBrowserBody = @{
    testCaseId = $testCase.id
    actionTypeId = 13  # OPEN_BROWSER
    sequence = 1
    description = "Abrir navegador Chrome"
    parameters = @{
        browser = "chromium"
        headless = "false"
    } | ConvertTo-Json
} | ConvertTo-Json

$step1 = Invoke-RestMethod -Uri "$apiUrl/testcases/$($testCase.id)/steps" -Method Post -Body $openBrowserBody -ContentType "application/json"
Write-Host "✓ Step OPEN_BROWSER adicionado (ID: $($step1.id))" -ForegroundColor Green

# 3. Adicionar step NAVIGATE
Write-Host "`n[3/4] Adicionando step NAVIGATE..." -ForegroundColor Yellow
$navigateBody = @{
    testCaseId = $testCase.id
    actionTypeId = 1  # NAVIGATE
    sequence = 2
    description = "Navegar para Google"
    parameters = @{
        url = "https://www.google.com"
    } | ConvertTo-Json
} | ConvertTo-Json

$step2 = Invoke-RestMethod -Uri "$apiUrl/testcases/$($testCase.id)/steps" -Method Post -Body $navigateBody -ContentType "application/json"
Write-Host "✓ Step NAVIGATE adicionado (ID: $($step2.id))" -ForegroundColor Green

# 4. Executar o teste
Write-Host "`n[4/4] Executando teste..." -ForegroundColor Yellow
Write-Host "Aguarde... O navegador será aberto!" -ForegroundColor Cyan

$executeBody = @{
    testCaseId = $testCase.id
    mode = "headed"  # Executar com interface visual
} | ConvertTo-Json

try {
    $execution = Invoke-RestMethod -Uri "$apiUrl/testcases/$($testCase.id)/execute" -Method Post -Body $executeBody -ContentType "application/json"
    
    Write-Host "`n=== Resultado da Execução ===" -ForegroundColor Cyan
    Write-Host "Status: $($execution.status)" -ForegroundColor $(if ($execution.status -eq "Success") { "Green" } else { "Red" })
    Write-Host "Início: $($execution.startTime)"
    Write-Host "Fim: $($execution.endTime)"
    Write-Host "Passos executados: $($execution.results.Count)"
    
    Write-Host "`n=== Resultados por Step ===" -ForegroundColor Cyan
    foreach ($result in $execution.results) {
        $statusColor = if ($result.status -eq "Success") { "Green" } else { "Red" }
        Write-Host "  [$($result.status)] $($result.stepDescription)" -ForegroundColor $statusColor
        if ($result.error) {
            Write-Host "    Erro: $($result.error)" -ForegroundColor Red
        }
    }
    
    Write-Host "`n=== Evidências Capturadas ===" -ForegroundColor Cyan
    $evidenceCount = ($execution.results | ForEach-Object { $_.evidences.Count } | Measure-Object -Sum).Sum
    Write-Host "Total de evidências: $evidenceCount" -ForegroundColor Green
    
    if ($evidenceCount -gt 0) {
        Write-Host "`nAs evidências foram salvas em:" -ForegroundColor Yellow
        foreach ($result in $execution.results) {
            foreach ($evidence in $result.evidences) {
                Write-Host "  - $($evidence.filePath)" -ForegroundColor Gray
            }
        }
    }
    
    Write-Host "`n✓ Teste executado com sucesso!" -ForegroundColor Green
    
} catch {
    Write-Host "`n✗ Erro ao executar teste:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    if ($_.ErrorDetails.Message) {
        Write-Host $_.ErrorDetails.Message -ForegroundColor Red
    }
}

Write-Host "`n=== Fim do Teste ===" -ForegroundColor Cyan
