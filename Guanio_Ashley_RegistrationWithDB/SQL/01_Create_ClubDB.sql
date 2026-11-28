-- Run this first in SSMS (connected to (localdb)\MSSQLLocalDB or your SQL Server).
-- Creates the ClubDB database and the ClubMembers table (Lab Table 1).

IF DB_ID('ClubDB') IS NULL
    CREATE DATABASE ClubDB;
GO

USE ClubDB;
GO

IF OBJECT_ID('dbo.ClubMembers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ClubMembers (
        ID         INT          NOT NULL PRIMARY KEY,
        StudentId  BIGINT       NOT NULL,
        FirstName  VARCHAR(50)  NULL,
        MiddleName VARCHAR(50)  NULL,
        LastName   VARCHAR(50)  NULL,
        Age        INT          NULL,
        Gender     VARCHAR(50)  NULL,
        Program    VARCHAR(50)  NULL
    );
END
GO

SELECT * FROM dbo.ClubMembers;
GO
