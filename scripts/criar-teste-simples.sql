-- Criar um test case mais simples que definitivamente vai funcionar

-- Deletar steps antigos
DELETE FROM TestSteps WHERE TestCaseId = 1;

-- Criar steps mais robustos
-- Step 1: OPEN_BROWSER
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 1, 1, '{"browser":"chromium"}', 'Abrir navegador Chrome');

-- Step 2: NAVIGATE  
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 2, 2, '{"url":"https://example.com"}', 'Navegar para Example.com');

-- Step 3: VERIFY_TEXT (verificar texto "Example Domain" que sempre existe)
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 8, 3, '{"selector":"h1","text":"Example Domain"}', 'Verificar título da página');

-- Atualizar descrição do test case
UPDATE TestCases 
SET Description = 'Teste simples - acessar Example.com e verificar título'
WHERE Id = 1;

-- Verificar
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
