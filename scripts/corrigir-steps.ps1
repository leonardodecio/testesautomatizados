# Script para corrigir os steps do test case 1 com parâmetros corretos

$baseUrl = "http://localhost:5000"

Write-Host "Corrigindo steps do test case 1..." -ForegroundColor Cyan

# Step 1: OPEN_BROWSER (ActionTypeId = 1)  
# Parâmetros: browser (chromium, firefox, webkit)
$step1 = @{
    actionTypeId = 1
    parametersJson = '{"browser":"chromium"}'
    description = "Abrir navegador Chrome"
} | ConvertTo-Json

Write-Host "Atualizando Step 1 (Abrir Navegador)..."
Invoke-RestMethod -Uri "$baseUrl/api/testcases/1/steps/1" -Method Put -Body $step1 -ContentType "application/json"

# Step 2: NAVIGATE (ActionTypeId = 2)
# Parâmetros: url
$step2 = @{
    actionTypeId = 2
    parametersJson = '{"url":"https://www.google.com"}'
    description = "Navegar para Google"
} | ConvertTo-Json

Write-Host "Atualizando Step 2 (Navegar)..."
Invoke-RestMethod -Uri "$baseUrl/api/testcases/1/steps/2" -Method Put -Body $step2 -ContentType "application/json"

# Step 3: VERIFY_VISIBLE (ActionTypeId = 9)
# Parâmetros: selector
$step3 = @{
    actionTypeId = 9
    parametersJson = '{"selector":"input[name=\""q\""]"}'
    description = "Verificar que campo de busca está visível"
} | ConvertTo-Json

Write-Host "Atualizando Step 3 (Verificar Visibilidade)..."
Invoke-RestMethod -Uri "$baseUrl/api/testcases/1/steps/3" -Method Put -Body $step3 -ContentType "application/json"

Write-Host "`nSteps atualizados com sucesso!" -ForegroundColor Green
Write-Host "Agora execute o test case novamente para ver o Playwright em ação!" -ForegroundColor Yellow
