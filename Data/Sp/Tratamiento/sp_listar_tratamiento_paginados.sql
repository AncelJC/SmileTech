CREATE OR ALTER PROCEDURE sp_listar_tratamiento_paginados
    @page INT,
    @pageSize INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.Id,
        t.Nombre,
        t.Descripcion,
        t.CategoriaTratamientoId,
        c.Nombre AS CategoriaNombre,
        t.Precio,
        t.DuracionMinutos,
        t.Activo
    FROM Tratamientos t
    LEFT JOIN CategoriaTratamientos c ON t.CategoriaTratamientoId = c.Id
    ORDER BY t.Id DESC
    OFFSET (@page - 1) * @pageSize ROWS
    FETCH NEXT @pageSize ROWS ONLY;

    SELECT COUNT(*)
    FROM Tratamientos;
END