
CREATE OR ALTER PROCEDURE sp_obtener_estadisticas_categoriaTratamiento
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        -- Estadísticas de categorías
        (SELECT COUNT(*)
         FROM CategoriaTratamientos) AS TotalCategorias,

        (SELECT COUNT(*)
         FROM CategoriaTratamientos
         WHERE Activo = 1) AS CategoriasActivas,

        (SELECT COUNT(*)
         FROM CategoriaTratamientos
         WHERE Activo = 0) AS CategoriasInactivas,

        -- Estadísticas de tratamientos
        (SELECT COUNT(*)
         FROM Tratamientos) AS TotalTratamientos,

        (SELECT COUNT(*)
         FROM Tratamientos
         WHERE Activo = 1) AS TratamientosActivos,

        (SELECT COUNT(*)
         FROM Tratamientos
         WHERE Activo = 0) AS TratamientosInactivos,

        -- Categorías que no tienen tratamientos
        (SELECT COUNT(*)
         FROM CategoriaTratamientos c
         WHERE NOT EXISTS
         (
             SELECT 1
             FROM Tratamientos t
             WHERE t.CategoriaTratamientoId = c.Id
         )) AS CategoriasSinTratamientos;

END;
