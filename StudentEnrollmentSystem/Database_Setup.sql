/*
    Database_Setup.sql
    Skills International - Student Enrollment System
    ------------------------------------------------
    Run this ONCE against your Database1.mdf (LocalDB) using
    SQL Server Object Explorer / SSMS "New Query" before running the app.

    Tables match the columns visible in the project's own screenshots:
      dbo.Student : regNo, firstname, lastname, dateOfBirth, gender, address,
                    email, mobilePhone, homePhone, parentname, nic, contactnumber
      dbo.Users   : Username, Password, FirstName, LastName, MobileNumber, Email, DOB
                    (used for both Login and Sign Up)
*/

IF OBJECT_ID('dbo.Student', 'U') IS NOT NULL DROP TABLE dbo.Student;
CREATE TABLE dbo.Student
(
    regNo           INT IDENTITY(1,1) PRIMARY KEY,
    firstname       NVARCHAR(50)  NOT NULL,
    lastname        NVARCHAR(50)  NOT NULL,
    dateOfBirth     DATE          NULL,
    gender          NVARCHAR(10)  NULL,
    address         NVARCHAR(200) NULL,
    email           NVARCHAR(100) NULL,
    mobilePhone     NVARCHAR(20)  NULL,
    homePhone       NVARCHAR(20)  NULL,
    parentname      NVARCHAR(50)  NULL,
    nic             NVARCHAR(20)  NULL,
    contactnumber   NVARCHAR(20)  NULL
);

IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
CREATE TABLE dbo.Users
(
    Username        NVARCHAR(50)  PRIMARY KEY,
    Password        NVARCHAR(50)  NOT NULL,
    FirstName       NVARCHAR(50)  NULL,
    LastName        NVARCHAR(50)  NULL,
    MobileNumber    NVARCHAR(20)  NULL,
    Email           NVARCHAR(100) NULL,
    DOB             DATE          NULL
);

-- Seed accounts so you can log in immediately (matches the demo data in your screenshots)
INSERT INTO dbo.Users (Username, Password, FirstName, LastName, MobileNumber, Email, DOB)
VALUES
    ('Admin',  'Skills@123', 'Admin',  'User',   NULL,          NULL,               NULL),
    ('Rishon', 'Abcd123!',   'Rishon', 'Adith',  '0767382045',  'rishon@gmail.com', '2002-02-25');
