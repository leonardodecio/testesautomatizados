-- ================================================
-- Script: Inserir Action Types no Banco de Dados
-- Descrição: Popula a tabela ActionTypes com todas as ações disponíveis
-- Data: 2026-05-20
-- ================================================

USE TAMP;
GO

-- Verificar se a tabela existe
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ActionTypes')
BEGIN
    PRINT 'ERRO: Tabela ActionTypes não existe!'
    RETURN
END
GO

-- Limpar ActionTypes existentes (CUIDADO: só execute se tiver certeza!)
-- DELETE FROM ActionTypes;

-- Inserir ActionTypes
SET IDENTITY_INSERT ActionTypes ON;
GO

-- 1. OPEN_BROWSER
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 1)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (1, 'OPEN_BROWSER', 'Abrir Navegador', 'Abre o navegador e inicia a sessão');

-- 2. NAVIGATE
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 2)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (2, 'NAVIGATE', 'Navegar', 'Navega para uma URL específica');

-- 3. CLICK
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 3)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (3, 'CLICK', 'Clicar', 'Clica em um elemento da página');

-- 4. FILL
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 4)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (4, 'FILL', 'Preencher', 'Preenche um campo de texto com um valor');

-- 5. SELECT
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 5)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (5, 'SELECT', 'Selecionar', 'Seleciona uma opção em um dropdown/select');

-- 6. CHECK
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 6)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (6, 'CHECK', 'Marcar', 'Marca um checkbox');

-- 7. UNCHECK
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 7)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (7, 'UNCHECK', 'Desmarcar', 'Desmarca um checkbox');

-- 8. VERIFY_TEXT
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 8)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (8, 'VERIFY_TEXT', 'Verificar Texto', 'Verifica se elemento contém um texto específico');

-- 9. VERIFY_VISIBLE
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 9)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (9, 'VERIFY_VISIBLE', 'Verificar Visibilidade', 'Verifica se um elemento está visível na página');

-- 10. WAIT
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 10)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (10, 'WAIT', 'Aguardar', 'Aguarda um tempo especificado');

-- 11. UPLOAD_FILE
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 11)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (11, 'UPLOAD_FILE', 'Enviar Arquivo', 'Faz upload de um arquivo');

-- 12. SWITCH_FRAME
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 12)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (12, 'SWITCH_FRAME', 'Trocar Frame', 'Muda o contexto para um iframe específico');

-- 13. CUSTOM
IF NOT EXISTS (SELECT * FROM ActionTypes WHERE Id = 13)
INSERT INTO ActionTypes (Id, Code, Name, Description)
VALUES (13, 'CUSTOM', 'Script Customizado', 'Executa código JavaScript personalizado na página');

SET IDENTITY_INSERT ActionTypes OFF;
GO

-- Exibir resultado
PRINT '=== ActionTypes Inseridos ===';
SELECT 
    Id,
    Code,
    Name,
    Description
FROM ActionTypes
ORDER BY Id;

PRINT '';
PRINT CAST(@@ROWCOUNT AS VARCHAR) + ' ActionTypes cadastrados com sucesso!';
GO
