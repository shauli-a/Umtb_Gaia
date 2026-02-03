



IF OBJECT_ID('dbo.OperationHistory', 'U') IS NOT NULL
    DROP TABLE dbo.OperationHistory;
GO

IF OBJECT_ID('dbo.Operations', 'U') IS NOT NULL
    DROP TABLE dbo.Operations;
GO

CREATE TABLE dbo.Operations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UX_Operations_Name UNIQUE,
    Script NVARCHAR(MAX) NOT NULL
);
GO

CREATE TABLE dbo.OperationHistory (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OperationName NVARCHAR(100) NOT NULL,
    FieldA NVARCHAR(MAX) NULL,
    FieldB NVARCHAR(MAX) NULL,
    Result NVARCHAR(MAX) NULL,
    ExecutionDate DATETIME DEFAULT GETDATE()
);
GO

-- Seed data
INSERT INTO dbo.Operations (Name, Script) VALUES ('Add', 'double.Parse(a) + double.Parse(b)');
INSERT INTO dbo.Operations (Name, Script) VALUES ('Concatenate', 'a + b');
INSERT INTO dbo.Operations (Name, Script) VALUES ('Multiply', 'double.Parse(a) * double.Parse(b)');
INSERT INTO dbo.Operations (Name, Script) VALUES ('Divide', 'double.Parse(a) / double.Parse(b)');
INSERT INTO dbo.Operations (Name, Script) VALUES ('Power', 'Math.Pow(double.Parse(a) , double.Parse(b))')

GO
