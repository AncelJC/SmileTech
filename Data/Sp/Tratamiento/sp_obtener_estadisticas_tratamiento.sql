CREATE OR ALTER PROCEDURE sp_obtener_estadisticas_tratamiento
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(*) AS TotalTratamientos,

        COALESCE(SUM(CASE WHEN Activo = 1 THEN 1 ELSE 0 END), 0) AS TratamientosActivos,

        COALESCE(SUM(CASE WHEN Activo = 0 THEN 1 ELSE 0 END), 0) AS TratamientosInactivos,

        COALESCE(AVG(Precio), 0) AS PrecioPromedio,

        COALESCE(AVG(CAST(DuracionMinutos AS DECIMAL(10,2))), 0)
            AS DuracionPromedio,

        (
            SELECT TOP 1 Nombre
            FROM Tratamientos
            ORDER BY Precio DESC, Id ASC
        ) AS TratamientoMasCostosoNombre,

        (
            SELECT TOP 1 Precio
            FROM Tratamientos
            ORDER BY Precio DESC, Id ASC
        ) AS TratamientoMasCostosoPrecio

    FROM Tratamientos;
END;
GO