CREATE OR ALTER PROCEDURE [dbo].[sp_GetIncidentsByStatus]
    @Status INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        i.Id,
        i.InternalCode,
        i.Title,
        i.Description,
        i.CategoryId,
        i.Severity,
        i.Status,
        i.RegistrationDate,
        i.InitialLog,
        c.Name AS CategoryName,
        c.Description AS CategoryDescription
    FROM Incidents i
    INNER JOIN Categories c ON i.CategoryId = c.Id
    WHERE i.Status = @Status
        AND c.IsActive = 1
    ORDER BY i.RegistrationDate DESC;
END

