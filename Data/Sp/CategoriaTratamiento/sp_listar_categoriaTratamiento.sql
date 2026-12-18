/*
CREATE PROCEDURE sp_listar_categoriaTratamiento
AS
BEGIN
    SELECT
        Id,
        Nombre,
        Descripcion,
        Activo
    FROM CategoriaTratamientos;
END
*/
CREATE OR ALTER PROCEDURE sp_listar_categoriatratamiento
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Nombre,
        Descripcion,
        Activo
    FROM CategoriaTratamientos
    WHERE Activo = 1
    ORDER BY Nombre ASC;
END;