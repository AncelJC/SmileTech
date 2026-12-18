CREATE OR ALTER PROCEDURE sp_listar_tratamiento
AS
SELECT
    t.Id,
    t.Nombre,
    t.Descripcion,
    t.CategoriaTratamientoId,
    c.Nombre AS CategoriaTratamiento,
    t.Precio,
    t.DuracionMinutos,
    t.Activo
FROM Tratamientos AS t
LEFT JOIN CategoriaTratamientos AS c
    ON t.CategoriaTratamientoId = c.Id
ORDER BY t.Id DESC;