
CREATE PROCEDURE dbo.usp_DashboardSmileTech
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FechaActual DATE = CAST(GETDATE() AS DATE);
    DECLARE @InicioMes DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);

    -- RESULTADO 1: Indicadores principales
    SELECT
        (SELECT COUNT(*)
         FROM dbo.Pacientes
         WHERE Activo = 1) AS TotalPacientes,

        (SELECT COUNT(*)
         FROM dbo.Citas
         WHERE Activo = 1
           AND FechaHora >= @FechaActual
           AND FechaHora < DATEADD(DAY, 1, @FechaActual)
           AND Estado <> 'Cancelada') AS CitasHoy,

        (SELECT COUNT(*)
         FROM dbo.Odontologos
         WHERE Activo = 1) AS OdontologosActivos,

        (SELECT ISNULL(SUM(MontoPagado), 0)
         FROM dbo.Pagos
         WHERE Fecha >= @InicioMes
           AND Fecha < DATEADD(MONTH, 1, @InicioMes)
           AND Estado <> 'Anulado') AS IngresosMes;

    -- RESULTADO 2: Ingresos de los últimos seis meses
    ;WITH Meses AS
    (
        SELECT
            DATEFROMPARTS(
                YEAR(DATEADD(MONTH, -5, GETDATE())),
                MONTH(DATEADD(MONTH, -5, GETDATE())),
                1
            ) AS FechaMes

        UNION ALL

        SELECT DATEADD(MONTH, 1, FechaMes)
        FROM Meses
        WHERE FechaMes < DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
    )
    SELECT
        FORMAT(M.FechaMes, 'MMM yyyy', 'es-PE') AS Mes,
        CAST(ISNULL(SUM(P.MontoPagado), 0) AS DECIMAL(10,2)) AS Total
    FROM Meses M
    LEFT JOIN dbo.Pagos P
        ON P.Fecha >= M.FechaMes
        AND P.Fecha < DATEADD(MONTH, 1, M.FechaMes)
        AND P.Estado <> 'Anulado'
    GROUP BY M.FechaMes
    ORDER BY M.FechaMes
    OPTION (MAXRECURSION 6);

    -- RESULTADO 3: Próximas citas
    SELECT TOP 8
        C.Id,
        C.FechaHora,
        CONCAT(P.Nombres, ' ', P.Apellidos) AS Paciente,
        CONCAT(O.Nombres, ' ', O.Apellidos) AS Odontologo,
        C.Motivo,
        C.Estado,
        C.DuracionMinutos
    FROM dbo.Citas C
    INNER JOIN dbo.Pacientes P
        ON P.Id = C.PacienteId
    INNER JOIN dbo.Odontologos O
        ON O.Id = C.OdontologoId
    WHERE C.Activo = 1
      AND C.FechaHora >= GETDATE()
      AND C.Estado NOT IN ('Cancelada', 'NoAsistio')
    ORDER BY C.FechaHora ASC;
END;
GO
