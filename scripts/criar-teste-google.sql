-- Criar novo caso de teste para Google
INSERT INTO TestCases (Name, Description, SystemId, IsActive, CreatedAt)
VALUES ('Teste Google', 'Valida carregamento da página do Google', 1, 1, GETUTCDATE());

DECLARE @TestCaseId INT = SCOPE_IDENTITY();

-- Step 1: Abrir navegador
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 1, 1, '{"browser":"chromium"}', 'Abrir navegador Chromium');

-- Step 2: Navegar para Google
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 2, 2, '{"url":"https://www.google.com"}', 'Navegar para Google');

-- Step 3: Verificar que o campo de busca está visível
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 9, 3, '{"selector":"textarea[name=q]"}', 'Verificar campo de busca visível');

-- Exibir resultado
SELECT 
    tc.Id AS TestCaseId,
    tc.Name,
    s.Id AS StepId,
    s.SequenceOrder,
    s.Description,
    at.Name AS ActionName,
    s.Parameters
FROM TestCases tc
JOIN TestSteps s ON tc.Id = s.TestCaseId
JOIN ActionTypes at ON s.ActionTypeId = at.Id
WHERE tc.Id = @TestCaseId
ORDER BY s.SequenceOrder;
