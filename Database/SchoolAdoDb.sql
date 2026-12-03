-- =============================================
-- App 1: ADO.NET + AngularJS
-- Database: SchoolAdoDb
-- =============================================
IF DB_ID('SchoolAdoDb') IS NULL
    CREATE DATABASE SchoolAdoDb;
GO

USE SchoolAdoDb;
GO

-- Drop in dependency order so the script can be re-run
IF OBJECT_ID('dbo.Courses', 'U') IS NOT NULL DROP TABLE dbo.Courses;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL,
    DateOfBirth  DATE          NOT NULL,
    Designation  NVARCHAR(10)  NOT NULL
                 CONSTRAINT CK_Users_Designation CHECK (Designation IN ('Teacher','Student')),
    Email        NVARCHAR(150) NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    CreatedAt    DATETIME2     NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME()
);
GO

CREATE TABLE dbo.Courses (
    CourseId    INT IDENTITY(1,1) CONSTRAINT PK_Courses PRIMARY KEY,
    Title       NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL,
    Credits     INT           NOT NULL
                CONSTRAINT CK_Courses_Credits CHECK (Credits BETWEEN 1 AND 10),
    CreatedBy   INT           NULL
                CONSTRAINT FK_Courses_Users REFERENCES dbo.Users(UserId),
    CreatedAt   DATETIME2     NOT NULL CONSTRAINT DF_Courses_CreatedAt DEFAULT SYSDATETIME()
);
GO

-- Seed data (courses only; users are created through the Register API
-- so their passwords are hashed properly by the application)
INSERT INTO dbo.Courses (Title, Description, Credits) VALUES
('Mathematics', 'Algebra, calculus and statistics', 4),
('Physics',     'Mechanics, optics and electricity', 4),
('English',     'Grammar, writing and literature',   3);
GO

-- Verification
SELECT * FROM dbo.Users;
SELECT * FROM dbo.Courses;
GO