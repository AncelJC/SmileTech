-- =============================================================
-- SEED DATA: PIEZAS DENTALES (SmileTech)
-- Inserta piezas (notación FDI) para los odontogramas existentes
-- usando los mismos estados/superficies que espera sp_agregar_pieza_dental.
-- =============================================================

SET NOCOUNT ON;

-- 1. Asegura que exista al menos un odontograma si la tabla está vacía
IF NOT EXISTS (SELECT 1 FROM [dbo].[Odontogramas])
BEGIN
    DECLARE @PacienteFallback INT = (SELECT TOP (1) [Id] FROM [dbo].[Pacientes] ORDER BY [Id]);
    IF @PacienteFallback IS NOT NULL
    BEGIN
        INSERT INTO [dbo].[Odontogramas] ([PacienteId], [Fecha], [Observaciones])
        VALUES (@PacienteFallback, SYSUTCDATETIME(), N'Odontograma inicial generado automáticamente.');
    END
END;

-- 2. Inserta piezas dentales para cada odontograma existente evitando duplicados
--    por (OdontogramaId, NumeroPieza), respetando la restricción lógica de sp_agregar_pieza_dental.
;WITH OdontogramasBase AS (
    SELECT [Id] AS [OdontogramaId]
    FROM [dbo].[Odontogramas]
),
CatalogoPiezas AS (
    SELECT N'18' AS [NumeroPieza], N'Ausente'       AS [Estado], N'Todas'          AS [Superficies], N'Tercera molar superior derecha ausente.'            AS [Observaciones] UNION ALL
    SELECT N'17',                  N'Restaurado',    N'O, M',          N'Resina compuesta oclusal-mesial en buen estado.'    AS [Observaciones] UNION ALL
    SELECT N'16',                  N'Caries',        N'O',             N'Lesión cariosa incipiente en fosa oclusal.'        AS [Observaciones] UNION ALL
    SELECT N'15',                  N'Sano',          N'Ninguna',       N'Sin patología aparente.'                           AS [Observaciones] UNION ALL
    SELECT N'14',                  N'Sano',          N'Ninguna',       N'Esmalte íntegro.'                                  AS [Observaciones] UNION ALL
    SELECT N'13',                  N'Sano',          N'Ninguna',       N'Canino superior derecho sin alteraciones.'          AS [Observaciones] UNION ALL
    SELECT N'12',                  N'Restaurado',    N'P',             N'Restauración estética palatina.'                   AS [Observaciones] UNION ALL
    SELECT N'11',                  N'Sano',          N'Ninguna',       N'Incisivo central superior derecho sano.'            AS [Observaciones] UNION ALL
    SELECT N'21',                  N'Caries',        N'M, V',          N'Desmineralización proximal y vestibular.'          AS [Observaciones] UNION ALL
    SELECT N'22',                  N'Sano',          N'Ninguna',       N'Sin observaciones.'                                 AS [Observaciones] UNION ALL
    SELECT N'23',                  N'Sano',          N'Ninguna',       N'Sin observaciones.'                                 AS [Observaciones] UNION ALL
    SELECT N'24',                  N'Endodoncia',    N'O, D',          N'Tratamiento de conducto previo con reconstrucción.' AS [Observaciones] UNION ALL
    SELECT N'25',                  N'Sano',          N'Ninguna',       N'Sin observaciones.'                                 AS [Observaciones] UNION ALL
    SELECT N'26',                  N'Corona',        N'Todas',         N'Corona cerámica adaptada.'                          AS [Observaciones] UNION ALL
    SELECT N'27',                  N'Sano',          N'Ninguna',       N'Sin observaciones.'                                 AS [Observaciones] UNION ALL
    SELECT N'28',                  N'Incluida',      N'Ninguna',       N'Retenida en evaluación radiográfica.'              AS [Observaciones] UNION ALL
    SELECT N'36',                  N'Restaurado',    N'O, V',          N'Amalgama/resina en surco vestibular.'              AS [Observaciones] UNION ALL
    SELECT N'37',                  N'Caries',        N'O, D',          N'Caries profunda; evaluar pulpa.'                   AS [Observaciones] UNION ALL
    SELECT N'46',                  N'Ausente',       N'Todas',         N'Extracción previa; valorar implante.'              AS [Observaciones] UNION ALL
    SELECT N'47',                  N'Sano',          N'Ninguna',       N'Sin observaciones.'                                 AS [Observaciones]
)
INSERT INTO [dbo].[PiezasDentales]
    ([OdontogramaId], [NumeroPieza], [Estado], [Superficies], [Observaciones])
SELECT
    o.[OdontogramaId],
    c.[NumeroPieza],
    c.[Estado],
    c.[Superficies],
    c.[Observaciones]
FROM OdontogramasBase o
CROSS JOIN CatalogoPiezas c
WHERE NOT EXISTS (
    SELECT 1
    FROM [dbo].[PiezasDentales] p
    WHERE p.[OdontogramaId] = o.[OdontogramaId]
      AND p.[NumeroPieza]   = c.[NumeroPieza]
);
GO

-- Verificación rápida
SELECT
    [OdontogramaId],
    COUNT(*) AS [TotalPiezas]
FROM [dbo].[PiezasDentales]
GROUP BY [OdontogramaId]
ORDER BY [OdontogramaId];
GO