select * from Odontologos

SET NOCOUNT ON;

;WITH OdontologosReales AS (
    SELECT 0 AS idx,  3 AS OdontologoId, N'Carlos Alberto Mendoza Torres'  AS NombreOdontologo UNION ALL
    SELECT 1,  4, N'María Fernanda Ramírez López'     UNION ALL
    SELECT 2,  5, N'José Antonio Castillo Vargas'     UNION ALL
    SELECT 3,  6, N'Andrea Patricia Flores Rojas'     UNION ALL
    SELECT 4,  7, N'Luis Fernando Gutiérrez Salazar'  UNION ALL
    SELECT 5,  8, N'Valeria Isabel Paredes Díaz'      UNION ALL
    SELECT 6,  9, N'Miguel Ángel Quispe Huamán'       UNION ALL
    SELECT 7, 10, N'Gabriela Elena Torres Medina'     UNION ALL
    SELECT 8, 11, N'Ricardo Javier Vargas León'       UNION ALL
    SELECT 9, 12, N'Claudia Beatriz Navarro Ruiz'
),
HistoriasNumeradas AS (
    SELECT
        [Id],
        (ROW_NUMBER() OVER (ORDER BY [Id]) - 1) % 10 AS idx
    FROM [dbo].[HistoriasClinicas]
)
UPDATE h
SET
    h.[OdontologoId]     = o.OdontologoId,
    h.[NombreOdontologo] = o.NombreOdontologo
FROM [dbo].[HistoriasClinicas] h
INNER JOIN HistoriasNumeradas hn ON h.[Id] = hn.[Id]
INNER JOIN OdontologosReales o ON hn.idx = o.idx;
GO



SET NOCOUNT ON;

;WITH OdontologosReales AS (
    SELECT 0 AS idx,  3 AS OdontologoId, N'Carlos Alberto Mendoza Torres'  AS NombreOdontologo UNION ALL
    SELECT 1,  4, N'María Fernanda Ramírez López'     UNION ALL
    SELECT 2,  5, N'José Antonio Castillo Vargas'     UNION ALL
    SELECT 3,  6, N'Andrea Patricia Flores Rojas'     UNION ALL
    SELECT 4,  7, N'Luis Fernando Gutiérrez Salazar'  UNION ALL
    SELECT 5,  8, N'Valeria Isabel Paredes Díaz'      UNION ALL
    SELECT 6,  9, N'Miguel Ángel Quispe Huamán'       UNION ALL
    SELECT 7, 10, N'Gabriela Elena Torres Medina'     UNION ALL
    SELECT 8, 11, N'Ricardo Javier Vargas León'       UNION ALL
    SELECT 9, 12, N'Claudia Beatriz Navarro Ruiz'
),
Secuencia AS (
    SELECT TOP (50)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a
    CROSS JOIN sys.all_objects b
)
INSERT INTO [dbo].[HistoriasClinicas]
(
    [PacienteId],
    [CitaId],
    [Fecha],
    [MotivoConsulta],
    [Diagnostico],
    [TratamientoRealizado],
    [Observaciones],
    [Recomendaciones],
    [OdontologoId],
    [NombreOdontologo]
)
SELECT
    ((s.n - 1) % 20) + 1 AS [PacienteId],
    NULL AS [CitaId],
    DATEADD(
        MINUTE,
        ((s.n * 37) % 480) + 540,
        DATEADD(DAY, -(55 - s.n), CAST(CAST(GETDATE() AS DATE) AS DATETIME2(7)))
    ) AS [Fecha],
    CASE (s.n % 10)
        WHEN 1 THEN N'Control odontológico semestral y limpieza general.'
        WHEN 2 THEN N'Dolor localizado al frío en molar inferior.'
        WHEN 3 THEN N'Evaluación de fractura en restauración antigua.'
        WHEN 4 THEN N'Sangrado gingival al cepillado.'
        WHEN 5 THEN N'Consulta por pigmentación dental y estética.'
        WHEN 6 THEN N'Molestia en tercera molar superior.'
        WHEN 7 THEN N'Seguimiento de tratamiento endodóntico.'
        WHEN 8 THEN N'Evaluación para rehabilitación protésica.'
        WHEN 9 THEN N'Hipersensibilidad dentinaria en sector anterior.'
        ELSE        N'Revisión postoperatoria y retiro de puntos.'
    END,
    CASE (s.n % 10)
        WHEN 1 THEN N'Salud periodontal estable con cálculo supragingival leve.'
        WHEN 2 THEN N'Caries dentinaria profunda en pieza 36 sin compromiso pulpar.'
        WHEN 3 THEN N'Filtración marginal en resina compuesta previa en pieza 25.'
        WHEN 4 THEN N'Gingivitis asociada a placa bacteriana generalizada.'
        WHEN 5 THEN N'Tinción extrínseca moderada en esmalte anterior.'
        WHEN 6 THEN N'Pericoronaritis leve en pieza 18.'
        WHEN 7 THEN N'Conducto obturado con evolución favorable.'
        WHEN 8 THEN N'Edentulismo parcial unitario en pieza 46.'
        WHEN 9 THEN N'Erosión cervical no cariosa en piezas 13 y 23.'
        ELSE        N'Cicatrización mucosa adecuada sin signos de infección.'
    END,
    CASE (s.n % 10)
        WHEN 1 THEN N'Profilaxis ultrasónica, pulido y aplicación de flúor barniz.'
        WHEN 2 THEN N'Remoción de tejido carioso y restauración con resina fotopolimerizable.'
        WHEN 3 THEN N'Recambio de restauración con adhesivo de última generación.'
        WHEN 4 THEN N'Destartraje ultrasónico e instrucción de higiene interdental.'
        WHEN 5 THEN N'Aclaramiento dental en consultorio con protección gingival.'
        WHEN 6 THEN N'Irrigación con clorhexidina al 0.12% y prescripción analgésica.'
        WHEN 7 THEN N'Control radiográfico periapical y sellado provisional.'
        WHEN 8 THEN N'Toma de impresión digital y prueba de estructura.'
        WHEN 9 THEN N'Aplicación de agente desensibilizante y resina cervical.'
        ELSE        N'Retiro de sutura, antiséptico local y control clínico.'
    END,
    CASE (s.n % 5)
        WHEN 0 THEN N'Paciente colaborador; sin complicaciones durante el procedimiento.'
        WHEN 1 THEN N'Tejidos blandos normocoloreados; se adjunta registro fotográfico.'
        WHEN 2 THEN N'Ligera molestia inicial controlada con anestesia tópica.'
        WHEN 3 THEN N'Se recomienda verificar oclusión en próximo control.'
        ELSE        N'Sin sangrado activo al finalizar la sesión.'
    END,
    CASE (s.n % 5)
        WHEN 0 THEN N'Cepillado 3 veces al día con pasta fluorada y uso de hilo dental.'
        WHEN 1 THEN N'Evitar alimentos muy duros o pigmentados durante 48 horas.'
        WHEN 2 THEN N'Acudir a control en 6 meses o antes si hay dolor.'
        WHEN 3 THEN N'Mantener enjuagues suaves según indicación profesional.'
        ELSE        N'Completar exámenes auxiliares solicitados antes de la siguiente cita.'
    END,
    o.OdontologoId,
    o.NombreOdontologo
FROM Secuencia s
INNER JOIN OdontologosReales o
    ON o.idx = (s.n - 1) % 10;
GO