-- ================================================
-- Script: Inserir Action Types para Testes de API
-- Descrição: Adiciona as ações de teste de API (IDs 14-21)
-- Data: 2026-05-26
-- Idempotente: pode ser re-executado sem efeitos colaterais
-- ================================================

USE TAMP;
GO

SET IDENTITY_INSERT ActionTypes ON;
GO

INSERT INTO ActionTypes (Id, Code, Name, Description)
SELECT v.Id, v.Code, v.Name, v.Description
FROM (VALUES
    (14, 'HTTP_REQUEST',         'Requisição HTTP',              'Executa uma chamada HTTP: GET, POST, PUT, DELETE ou PATCH'),
    (15, 'ASSERT_STATUS',        'Verificar Status Code',        'Verifica o HTTP status code da última resposta (ex: 200, 201, 404)'),
    (16, 'ASSERT_BODY',          'Verificar Corpo da Resposta',  'Verifica valor no JSON da resposta usando expressão JSONPath'),
    (17, 'ASSERT_HEADER',        'Verificar Header',             'Verifica o valor de um header HTTP na resposta'),
    (18, 'EXTRACT_VALUE',        'Extrair Valor',                'Extrai valor do JSON usando JSONPath e salva em variável de sessão'),
    (19, 'SET_VARIABLE',         'Definir Variável',             'Define variável de sessão com valor fixo ou composto (suporta {{outraVar}})'),
    (20, 'USE_VARIABLE',         'Usar Variável',                'Substitui {{nomeDaVariavel}} pelo valor da sessão em qualquer parâmetro'),
    (21, 'ASSERT_RESPONSE_TIME', 'Verificar Tempo de Resposta',  'Falha se a última resposta HTTP demorou mais que o limite em ms')
) AS v(Id, Code, Name, Description)
WHERE NOT EXISTS (SELECT 1 FROM ActionTypes WHERE ActionTypes.Id = v.Id);

SET IDENTITY_INSERT ActionTypes OFF;
GO

-- Confirmar resultado
PRINT '=== ActionTypes de API Inseridos ===';
SELECT Id, Code, Name FROM ActionTypes WHERE Id BETWEEN 14 AND 21 ORDER BY Id;
GO
