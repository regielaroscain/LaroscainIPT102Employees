CREATE PROCEDURE [dbo].[GetAllEmployees]
AS
BEGIN
    SELECT * FROM Employee
    ORDER BY Id DESC;
END
