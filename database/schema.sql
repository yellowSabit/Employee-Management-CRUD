-- Employee Management System: database schema
-- Run this script in SSMS (or SQL Server Object Explorer) before starting the application.

IF DB_ID('EmployeeManagementDB') IS NULL
    CREATE DATABASE EmployeeManagementDB;
GO

USE EmployeeManagementDB;
GO

IF OBJECT_ID('tbl_users', 'U') IS NULL
CREATE TABLE tbl_users (
    UserID   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL
);
GO

IF OBJECT_ID('Emp_details', 'U') IS NULL
CREATE TABLE Emp_details (
    EmpId      NVARCHAR(20)  NOT NULL PRIMARY KEY,
    EmpName    NVARCHAR(100) NOT NULL,
    EmpAge     NVARCHAR(10)  NULL,
    EmpContact NVARCHAR(20)  NULL,
    EmpGender  NVARCHAR(10)  NULL
);
GO
