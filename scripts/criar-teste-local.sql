-- Criar teste usando o próprio frontend local

-- Deletar steps antigos
DELETE FROM TestSteps WHERE TestCaseId = 1;

-- Step 1: OPEN_BROWSER
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 1, 1, '{"browser":"chromium"}', 'Abrir navegador Chrome');

-- Step 2: NAVIGATE para o frontend local
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 2, 2, '{"url":"http://localhost:5174"}', 'Navegar para TAMP Frontend');

-- Step 3: VERIFY_VISIBLE - verificar que o h1 está visível (não precisa de texto específico)
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 9, 3, '{"selector":"h1"}', 'Verificar que título h1 está visível');

-- Atualizar descrição do test case
UPDATE TestCases 
SET Name = 'Teste TAMP Frontend',
    Description = 'Verifica se o frontend TAMP está acessível'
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
