-- ============================================================================
-- Lab 5 — ADO.NET & SQL Server: SchoolDb Setup Script
-- Creates SchoolDb, Students table, Courses table (Task 3 Stretch),
-- and inserts initial seed rows.
-- ============================================================================

IF DB_ID('SchoolDb') IS NULL
BEGIN
    CREATE DATABASE SchoolDb;
END
GO

USE SchoolDb;
GO

-- Courses table (used in Task 3 Stretch)
IF OBJECT_ID('dbo.Courses', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Courses (
        Id         INT IDENTITY(1,1) PRIMARY KEY,
        CourseCode NVARCHAR(20)  NOT NULL,
        CourseName NVARCHAR(100) NOT NULL
    );
END
GO

-- Students table (used across Task 1, Task 2, and Task 3)
IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        Id       INT IDENTITY(1,1) PRIMARY KEY,
        Name     NVARCHAR(100) NOT NULL,
        Major    NVARCHAR(100) NOT NULL,
        Age      INT           NOT NULL CHECK (Age > 0),
        CourseId INT           NULL CONSTRAINT FK_Students_Courses FOREIGN KEY REFERENCES dbo.Courses(Id)
    );
END
GO

-- Seed Courses if empty
IF NOT EXISTS (SELECT 1 FROM dbo.Courses)
BEGIN
    INSERT INTO dbo.Courses (CourseCode, CourseName) VALUES
        ('ICT-415', 'Windows Programming I'),
        ('CS-301',  'Database Systems'),
        ('SE-402',  'Software Engineering'),
        ('NET-310', 'Computer Networks');
END
GO

-- Task 1 Requirement: Insert 3 rows into Students
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (Name, Major, Age, CourseId) VALUES
        ('Yousef Mahmoud', 'Software Engineering', 21, 1),
        ('Malak Mostafa',  'Computer Science',     20, 2),
        ('Omar Khaled',    'Information Tech',     22, 3);
END
GO

-- Verify created data
SELECT * FROM dbo.Courses;
SELECT * FROM dbo.Students;
GO
