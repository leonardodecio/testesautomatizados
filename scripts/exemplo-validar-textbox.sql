-- Exemplo: Validar presença de campos de login
-- Cenário: Verificar que textboxes de usuário e senha estão visíveis

INSERT INTO TestCases (Name, Description, SystemId, IsActive, CreatedAt)
VALUES ('Validar Campos de Login', 'Verifica se os campos de login estão visíveis', 1, 1, GETUTCDATE());

DECLARE @TestCaseId INT = SCOPE_IDENTITY();

-- Step 1: Abrir navegador
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 1, 1, '{"browser":"chromium"}', 'Abrir navegador');

-- Step 2: Navegar para página de login
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 2, 2, '{"url":"http://localhost:5174/login"}', 'Acessar página de login');

-- Step 3: Verificar que campo de usuário está visível
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 9, 3, '{"selector":"input[name=\"username\"]"}', 'Validar campo Username visível');

-- Step 4: Verificar que campo de senha está visível
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 9, 4, '{"selector":"input[type=\"password\"]"}', 'Validar campo Senha visível');

-- Step 5: Verificar botão de login visível
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 9, 5, '{"selector":"button[type=\"submit\"]:has-text(\"Entrar\")"}', 'Validar botão Login visível');

-- Exibir resultado
SELECT 
    tc.Id AS TestCaseId,
    tc.Name,
    s.SequenceOrder,
    s.Description,
    at.Name AS ActionName,
    s.Parameters
FROM TestCases tc
JOIN TestSteps s ON tc.Id = s.TestCaseId
JOIN ActionTypes at ON s.ActionTypeId = at.Id
WHERE tc.Id = @TestCaseId
ORDER BY s.SequenceOrder;
