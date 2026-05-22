# Criar caso de teste: Validar Google
$apiUrl = "http://localhost:5000/api"

Write-Host "`n=== Criando Caso de Teste: Validar Acesso ao Google ===`n" -ForegroundColor Cyan

# 1. Criar caso de teste
Write-Host "[1/5] Criando caso de teste..." -ForegroundColor Yellow
$createTestBody = @{
    name = "Validar Acesso ao Google"
    description = "Abre o navegador Chrome, acessa o Google e valida que a pagina foi carregada"
    systemId = 1
    isActive = $true
} | ConvertTo-Json

$testCase = Invoke-RestMethod -Uri "$apiUrl/testcases" -Method Post -Body $createTestBody -ContentType "application/json"
Write-Host "  OK Caso de teste criado: ID $($testCase.id)`n" -ForegroundColor Green

# 2. Step 1: OPEN_BROWSER
Write-Host "[2/5] Adicionando Step 1: OPEN_BROWSER..." -ForegroundColor Yellow
$step1Body = @{
    testCaseId = $testCase.id
    actionTypeId = 1
    sequence = 1
    description = "Abrir navegador Chrome"
    parameters = (@{
        browser = "chromium"
        headless = "false"
    } | ConvertTo-Json)
} | ConvertTo-Json

$step1 = Invoke-RestMethod -Uri "$apiUrl/testcases/$($testCase.id)/steps" -Method Post -Body $step1Body -ContentType "application/json"
Write-Host "  OK Step 1 adicionado: ID $($step1.id)`n" -ForegroundColor Green

# 3. Step 2: NAVIGATE
Write-Host "[3/5] Adicionando Step 2: NAVIGATE..." -ForegroundColor Yellow
$step2Body = @{
    testCaseId = $testCase.id
    actionTypeId = 2
    sequence = 2
    description = "Navegar para Google"
    parameters = (@{
        url = "https://www.google.com"
    } | ConvertTo-Json)
} | ConvertTo-Json

$step2 = Invoke-RestMethod -Uri "$apiUrl/testcases/$($testCase.id)/steps" -Method Post -Body $step2Body -ContentType "application/json"
Write-Host "  OK Step 2 adicionado: ID $($step2.id)`n" -ForegroundColor Green

# 4. Step 3: VERIFY_VISIBLE
Write-Host "[4/5] Adicionando Step 3: VERIFY_VISIBLE..." -ForegroundColor Yellow
$step3Body = @{
    testCaseId = $testCase.id
    actionTypeId = 9
    sequence = 3
    description = "Validar campo de busca visivel"
    parameters = (@{
        selector = "textarea[name='q']"
        selectorType = "CSS"
    } | ConvertTo-Json)
} | ConvertTo-Json

$step3 = Invoke-RestMethod -Uri "$apiUrl/testcases/$($testCase.id)/steps" -Method Post -Body $step3Body -ContentType "application/json"
Write-Host "  OK Step 3 adicionado: ID $($step3.id)`n" -ForegroundColor Green

# 5. Mostrar resumo
Write-Host "[5/5] Caso de teste criado com sucesso!`n" -ForegroundColor Green
Write-Host "=== Resumo ===" -ForegroundColor Cyan
Write-Host "ID: $($testCase.id)" -ForegroundColor White
Write-Host "Nome: $($testCase.name)" -ForegroundColor White
Write-Host "Steps: 3 (OPEN_BROWSER, NAVIGATE, VERIFY_VISIBLE)`n" -ForegroundColor White
Write-Host "Para executar:" -ForegroundColor Yellow
Write-Host "  Frontend: http://localhost:5174/test-cases" -ForegroundColor White
Write-Host "  API: POST http://localhost:5000/api/testcases/$($testCase.id)/execute`n" -ForegroundColor White
