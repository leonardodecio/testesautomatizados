-- Exemplo: Teste de navegação por menu
-- Cenário: Acessar sistema > Menu "Cadastros" > Submenu "Usuários"

INSERT INTO TestCases (Name, Description, SystemId, IsActive, CreatedAt)
VALUES ('Navegação por Menu - Usuários', 'Acessa o cadastro de usuários pelo menu', 1, 1, GETUTCDATE());

DECLARE @TestCaseId INT = SCOPE_IDENTITY();

-- Step 1: Abrir navegador
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 1, 1, '{"browser":"chromium"}', 'Abrir navegador');

-- Step 2: Navegar para aplicação
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 2, 2, '{"url":"http://localhost:5174"}', 'Acessar aplicação');

-- Step 3: Clicar no menu principal "Cadastros"
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 3, 3, '{"selector":"nav.navbar >> text=Cadastros"}', 'Abrir menu Cadastros');

-- Step 4: Aguardar menu abrir (500ms)
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 10, 4, '{"ms":"500"}', 'Aguardar menu expandir');

-- Step 5: Clicar no submenu "Usuários"
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 3, 5, '{"selector":"div.dropdown-menu >> a:has-text(\"Usuários\")"}', 'Clicar em Usuários');

-- Step 6: Verificar que chegou na página correta
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (@TestCaseId, 9, 6, '{"selector":"h1:has-text(\"Lista de Usuários\")"}', 'Verificar título da página');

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
