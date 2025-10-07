IF DB_ID('NotesAppDb') IS NULL
BEGIN
    CREATE DATABASE NotesAppDb;
END
GO

USE NotesAppDb;
GO

IF OBJECT_ID('dbo.Notes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notes
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        Priority INT NOT NULL DEFAULT 1,   -- 0 = Low, 1 = Medium, 2 = High
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        UpdatedAt DATETIME2 NULL
    );
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.indexes WHERE name = 'IX_Notes_CreatedAt' AND object_id = OBJECT_ID('dbo.Notes')
)
BEGIN
    CREATE INDEX IX_Notes_CreatedAt ON dbo.Notes (CreatedAt DESC);
END
GO
