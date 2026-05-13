CREATE TABLE [dbo].[Employee]
(
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName  NVARCHAR(100) NOT NULL,
    Position  NVARCHAR(100) NOT NULL,
    Salary    DECIMAL(18,2) NOT NULL
);
