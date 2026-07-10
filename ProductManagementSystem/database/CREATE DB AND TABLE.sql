CREATE DATABASE PRODUCT_MANAGEMENT_SYSTEM;

--CREATE TABLE
IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]            INT             NOT NULL IDENTITY(1,1) PRIMARY KEY,
        [UserId]        NVARCHAR(50)    NOT NULL,
        [PasswordHash]  NVARCHAR(MAX)   NOT NULL,
        [PasswordSalt]  NVARCHAR(MAX)   NOT NULL,
        [CreatedAt]     DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Users_UserId')
BEGIN
    CREATE UNIQUE INDEX [IX_Users_UserId] ON [dbo].[Users] ([UserId]);
END;
GO

IF OBJECT_ID(N'[dbo].[Products]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Products] (
        [Id]            INT             NOT NULL IDENTITY(1,1) PRIMARY KEY,
        [Name]          NVARCHAR(150)   NOT NULL,
        [Description]   NVARCHAR(1000)  NOT NULL,
        [Price]         DECIMAL(18,2)   NOT NULL,
        [CreatedAt]     DATETIME2       NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Products_Name')
BEGIN
    CREATE INDEX [IX_Products_Name] ON [dbo].[Products] ([Name]);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Products_Price')
BEGIN
    CREATE INDEX [IX_Products_Price] ON [dbo].[Products] ([Price]);
END;
GO
