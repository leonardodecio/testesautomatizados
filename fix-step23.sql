UPDATE TestSteps 
SET Parameters = '{"selector": "#nm_empresa"}'
WHERE Id = 23;

SELECT Id, Description, Parameters 
FROM TestSteps 
WHERE Id = 23;
