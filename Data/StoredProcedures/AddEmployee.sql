CREATE PROCEDURE [dbo].[AddEmployee]
    @FirstName NVARCHAR(100),
    @LastName  NVARCHAR(100),
    @Position  NVARCHAR(100),
    @Salary    DECIMAL(18,2)
AS
BEGIN
    INSERT INTO Employee (FirstName, LastName, Position, Salary)
    VALUES (@FirstName, @LastName, @Position, @Salary);
END
