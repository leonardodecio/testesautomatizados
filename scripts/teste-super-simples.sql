-- Teste super simples - apenas abrir e navegar

-- Deletar TODOS os steps
DELETE FROM TestSteps WHERE TestCaseId = 1;

-- Step 1: OPEN_BROWSER
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 1, 1, '{"browser":"chromium"}', 'Abrir navegador');

-- Step 2: NAVIGATE 
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 2, 2, '{"url":"http://localhost:5174"}', 'Navegar para frontend');

-- Apenas 2 steps - se isso funcionar, o Playwright está OK
UPDATE TestCases 
SET Name = 'Teste Simples',
    Description = 'Apenas abre navegador e navega'
WHERE Id = 1;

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
