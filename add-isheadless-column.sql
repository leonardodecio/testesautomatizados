-- Adicionar coluna IsHeadless na tabela TestCases
ALTER TABLE TestCases
ADD IsHeadless BIT NOT NULL DEFAULT 1;

-- Verificar resultado
SELECT TOP 5 Id, Name, IsActive, IsHeadless, CreatedAt
FROM TestCases;
