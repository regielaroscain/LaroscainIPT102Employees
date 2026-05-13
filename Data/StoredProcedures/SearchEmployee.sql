CREATE PROCEDURE [dbo].[SearchEmployee]
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Employee
    WHERE FirstName LIKE '%' + @Keyword + '%'
       OR LastName  LIKE '%' + @Keyword + '%'
       OR Position  LIKE '%' + @Keyword + '%'
    ORDER BY Id DESC;
END
