USE mockTaskdb;
GO

ALTER TABLE Tasks
ADD Username VARCHAR(100) NULL; 


UPDATE Tasks
SET Username = 'Kamogelo'
WHERE Username IS NULL;