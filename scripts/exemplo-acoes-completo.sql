-- ================================================
-- Script: Exemplo Completo de Todas as Ações
-- Descrição: Cria um test case demonstrando todas as ações disponíveis
-- Data: 2026-05-20
-- ================================================

USE TAMP;
GO

DECLARE @TestCaseId INT;
DECLARE @SystemId INT = 1; -- Ajuste conforme necessário

-- Verificar se sistema existe, senão criar um de exemplo
IF NOT EXISTS (SELECT * FROM Systems WHERE Id = @SystemId)
BEGIN
    INSERT INTO Systems (Name, Description, Url)
    VALUES ('Sistema Demo', 'Sistema de demonstração', 'https://demo.playwright.dev/todomvc');
    
    SET @SystemId = SCOPE_IDENTITY();
    PRINT 'Sistema Demo criado com ID: ' + CAST(@SystemId AS VARCHAR);
END

-- Criar Test Case
INSERT INTO TestCases (Name, Description, SystemId, IsActive, IsHeadless, CreatedAt)
VALUES (
    'Demonstração - Todas as Ações',
    'Test case demonstrando o uso de todas as ações disponíveis no TAMP',
    @SystemId,
    1, -- IsActive
    0, -- IsHeadless (headed para ver execução)
    GETDATE()
);

SET @TestCaseId = SCOPE_IDENTITY();
PRINT 'Test Case criado com ID: ' + CAST(@TestCaseId AS VARCHAR);

-- =============================================
-- ADICIONAR STEPS (Exemplos de todas as ações)
-- =============================================

-- STEP 1: OPEN_BROWSER
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    1, -- OPEN_BROWSER
    1,
    '{"browser":"chromium"}',
    'Abrir navegador Chromium'
);

-- STEP 2: NAVIGATE
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    2, -- NAVIGATE
    2,
    '{"url":"https://demo.playwright.dev/todomvc"}',
    'Navegar para aplicação TodoMVC'
);

-- STEP 3: FILL
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    4, -- FILL
    3,
    '{"selector":".new-todo","value":"Comprar leite"}',
    'Preencher campo com tarefa'
);

-- STEP 4: CLICK (pressionar Enter via script customizado)
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    13, -- CUSTOM (para pressionar Enter)
    4,
    '{"script":"document.querySelector(''.new-todo'').dispatchEvent(new KeyboardEvent(''keypress'',{key:''Enter'',keyCode:13}))"}',
    'Pressionar Enter para adicionar tarefa'
);

-- STEP 5: WAIT (aguardar tarefa ser adicionada)
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    10, -- WAIT
    5,
    '{"ms":"1000"}',
    'Aguardar 1 segundo'
);

-- STEP 6: VERIFY_VISIBLE
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    9, -- VERIFY_VISIBLE
    6,
    '{"selector":".todo-list li"}',
    'Verificar que tarefa está visível'
);

-- STEP 7: VERIFY_TEXT
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    8, -- VERIFY_TEXT
    7,
    '{"selector":".todo-list li label","text":"Comprar leite"}',
    'Verificar texto da tarefa'
);

-- STEP 8: CHECK (marcar como completa)
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    6, -- CHECK
    8,
    '{"selector":".todo-list li input[type=checkbox]"}',
    'Marcar tarefa como completa'
);

-- STEP 9: WAIT
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    10, -- WAIT
    9,
    '{"ms":"500"}',
    'Aguardar animação'
);

-- STEP 10: VERIFY_TEXT (contador de itens)
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (
    @TestCaseId,
    8, -- VERIFY_TEXT
    10,
    '{"selector":".todo-count","text":"0 items left"}',
    'Verificar contador de tarefas pendentes'
);

-- =============================================
-- EXEMPLO COM SELECT (precisa de página com dropdown)
-- =============================================

-- Adicionar comentário sobre SELECT
PRINT '';
PRINT 'EXEMPLO DE SELECT (adicionar quando tiver página com dropdown):';
PRINT 'INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)';
PRINT 'VALUES (@TestCaseId, 5, 11, ''{"selector":"#estado","value":"SP"}'', ''Selecionar estado'');';

-- =============================================
-- EXEMPLO COM UNCHECK
-- =============================================

PRINT '';
PRINT 'EXEMPLO DE UNCHECK (desmarcar checkbox):';
PRINT 'INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)';
PRINT 'VALUES (@TestCaseId, 7, 12, ''{"selector":"#notificacoes"}'', ''Desmarcar notificações'');';

-- =============================================
-- EXEMPLO COM UPLOAD_FILE
-- =============================================

PRINT '';
PRINT 'EXEMPLO DE UPLOAD_FILE:';
PRINT 'INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)';
PRINT 'VALUES (@TestCaseId, 11, 13, ''{"selector":"#upload","file":"C:\\\\docs\\\\arquivo.pdf"}'', ''Upload de arquivo'');';

-- =============================================
-- EXEMPLO COM SWITCH_FRAME
-- =============================================

PRINT '';
PRINT 'EXEMPLO DE SWITCH_FRAME (trocar para iframe):';
PRINT 'INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)';
PRINT 'VALUES (@TestCaseId, 12, 14, ''{"frame":"nomeDoFrame"}'', ''Trocar para iframe'');';

-- =============================================
-- EXIBIR RESULTADO
-- =============================================

PRINT '';
PRINT '=== Test Case Criado ===';
SELECT 
    tc.Id AS TestCaseId,
    tc.Name,
    tc.Description,
    tc.SystemId,
    tc.IsActive,
    tc.IsHeadless,
    COUNT(ts.Id) AS TotalSteps
FROM TestCases tc
LEFT JOIN TestSteps ts ON tc.Id = ts.TestCaseId
WHERE tc.Id = @TestCaseId
GROUP BY tc.Id, tc.Name, tc.Description, tc.SystemId, tc.IsActive, tc.IsHeadless;

PRINT '';
PRINT '=== Steps do Test Case ===';
SELECT 
    ts.SequenceOrder AS [#],
    at.Name AS [Ação],
    ts.Description AS [Descrição],
    ts.Parameters AS [Parâmetros]
FROM TestSteps ts
INNER JOIN ActionTypes at ON ts.ActionTypeId = at.Id
WHERE ts.TestCaseId = @TestCaseId
ORDER BY ts.SequenceOrder;

PRINT '';
PRINT '✅ Test Case criado com sucesso!';
PRINT 'Para executar: Acesse a interface e clique em "Executar" no test case ID ' + CAST(@TestCaseId AS VARCHAR);
GO
