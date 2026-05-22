-- Teste super simples com about:blank que sempre funciona
DELETE FROM TestSteps WHERE TestCaseId = 1;

INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 1, 1, '{"browser":"chromium"}', 'Abrir navegador');

INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Parameters, Description)
VALUES (1, 2, 2, '{"url":"about:blank"}', 'Navegar para página em branco');

-- Verificar resultado
SELECT 
    s.Id,
    s.SequenceOrder,
    s.Description,
    at.Name AS ActionName,
    s.Parameters
FROM TestSteps s
JOIN ActionTypes at ON s.ActionTypeId = at.Id
WHERE TestCaseId = 1
ORDER BY SequenceOrder;
