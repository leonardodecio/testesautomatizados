-- Primeiro, incrementar a sequência do step 23 (validação)
UPDATE TestSteps 
SET SequenceOrder = 6 
WHERE Id = 23;

-- Insertar novo step 5: aguardar 3 segundos
INSERT INTO TestSteps (TestCaseId, ActionTypeId, SequenceOrder, Description, Parameters)
VALUES (
    3,                    -- TestCaseId
    3,                    -- ActionTypeId (WAIT)
    5,                    -- SequenceOrder
    'Aguardar carregamento da tela',
    '{"duration": 3000}'  -- 3 segundos
);

-- Verificar resultado
SELECT s.Id, s.SequenceOrder, s.Description, at.Name AS ActionName, s.Parameters 
FROM TestSteps s 
JOIN ActionTypes at ON s.ActionTypeId = at.Id 
WHERE s.TestCaseId = 3 
ORDER BY s.SequenceOrder;
