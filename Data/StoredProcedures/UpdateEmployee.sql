CREATE PROCEDURE [dbo].[UpdateEmployee]
    @Id        INT,
    @FirstName NVARCHAR(100),
    @LastName  NVARCHAR(100),
    @Position  NVARCHAR(100),
    @Salary    DECIMAL(18,2)
AS
BEGIN
    UPDATE Employee
    SET FirstName = @FirstName,
        LastName  = @LastName,
        Position  = @Position,
        Salary    = @Salary
    WHERE Id = @Id;
END
