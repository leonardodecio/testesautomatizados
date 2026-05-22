-- Criar tabela TestScenarios
CREATE TABLE TestScenarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    SystemId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL
);

-- Criar tabela de associação TestScenarioTestCases
CREATE TABLE TestScenarioTestCases (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TestScenarioId INT NOT NULL,
    TestCaseId INT NOT NULL,
    ExecutionOrder INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_TestScenarioTestCases_TestScenario FOREIGN KEY (TestScenarioId) 
        REFERENCES TestScenarios(Id) ON DELETE CASCADE,
    CONSTRAINT FK_TestScenarioTestCases_TestCase FOREIGN KEY (TestCaseId) 
        REFERENCES TestCases(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_TestScenarioTestCases_Scenario_TestCase UNIQUE (TestScenarioId, TestCaseId)
);

-- Criar tabela TestScenarioExecutions
CREATE TABLE TestScenarioExecutions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TestScenarioId INT NOT NULL,
    Status INT NOT NULL DEFAULT 1, -- 1=Pending, 2=Running, 3=Success, 4=Failed
    StartedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CompletedAt DATETIME2 NULL,
    ErrorMessage NVARCHAR(MAX) NULL,
    CONSTRAINT FK_TestScenarioExecutions_TestScenario FOREIGN KEY (TestScenarioId) 
        REFERENCES TestScenarios(Id) ON DELETE CASCADE
);

-- Criar índices para performance
CREATE INDEX IX_TestScenarios_SystemId ON TestScenarios(SystemId);
CREATE INDEX IX_TestScenarios_IsActive ON TestScenarios(IsActive);
CREATE INDEX IX_TestScenarioTestCases_TestScenarioId ON TestScenarioTestCases(TestScenarioId);
CREATE INDEX IX_TestScenarioTestCases_ExecutionOrder ON TestScenarioTestCases(TestScenarioId, ExecutionOrder);
CREATE INDEX IX_TestScenarioExecutions_TestScenarioId ON TestScenarioExecutions(TestScenarioId);
CREATE INDEX IX_TestScenarioExecutions_Status ON TestScenarioExecutions(Status);

-- Inserir cenário de exemplo
INSERT INTO TestScenarios (Name, Description, SystemId, IsActive)
VALUES ('Cenário de Regressão Completa', 'Testa funcionalidades principais do sistema', 1, 1);

DECLARE @ScenarioId INT = SCOPE_IDENTITY();

-- Adicionar test cases existentes ao cenário (assumindo que existem test cases 1, 2, 3)
INSERT INTO TestScenarioTestCases (TestScenarioId, TestCaseId, ExecutionOrder)
SELECT @ScenarioId, Id, ROW_NUMBER() OVER (ORDER BY Id)
FROM TestCases
WHERE Id IN (1, 2, 3);

-- Verificar resultado
SELECT 
    ts.Id AS ScenarioId,
    ts.Name AS ScenarioName,
    tstc.ExecutionOrder,
    tc.Id AS TestCaseId,
    tc.Name AS TestCaseName
FROM TestScenarios ts
LEFT JOIN TestScenarioTestCases tstc ON ts.Id = tstc.TestScenarioId
LEFT JOIN TestCases tc ON tstc.TestCaseId = tc.Id
WHERE ts.Id = @ScenarioId
ORDER BY tstc.ExecutionOrder;
