-- Corrigir parâmetros dos steps do test case 1

-- Step 1: OPEN_BROWSER - precisa do browser type
UPDATE TestSteps 
SET Parameters = '{"browser":"chromium"}', 
    Description = 'Abrir navegador Chrome'
WHERE Id = 1;

-- Step 2: NAVIGATE - precisa da URL
UPDATE TestSteps 
SET Parameters = '{"url":"https://www.google.com"}',
    Description = 'Navegar para Google' 
WHERE Id = 2;

-- Step 3: VERIFY_VISIBLE - precisa do seletor
UPDATE TestSteps 
SET Parameters = '{"selector":"input[name=q]"}',
    Description = 'Verificar campo de busca visível'
WHERE Id = 3;

-- Verificar os updates
SELECT 
    ts.Id,
    ts.SequenceOrder,
    ts.Description,
    at.Name as ActionName,
    ts.Parameters
FROM TestSteps ts
INNER JOIN ActionTypes at ON ts.ActionTypeId = at.Id
WHERE ts.TestCaseId = 1
ORDER BY ts.SequenceOrder;
