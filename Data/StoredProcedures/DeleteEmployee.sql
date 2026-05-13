CREATE PROCEDURE [dbo].[DeleteEmployee]
    @Id INT
AS
BEGIN
    DELETE FROM Employee
    WHERE Id = @Id;
END
