/*
USE [smilebd];
GO

INSERT INTO [dbo].[Materiales] (
    [Nombre],
    [Descripcion],
    [UnidadMedida],
    [StockActual],
    [StockMinimo],
    [PrecioCompra],
    [Activo]
)
VALUES
    (N'Guantes de nitrilo sin polvo (Talla M)', N'Guantes descartables de examen clínico con alta sensibilidad táctil para atención odontológica.', N'Caja x100', 45, 20, 28.50, 1),
    (N'Mascarillas quirúrgicas tricapa', N'Mascarillas médicas con ajuste nasal y filtración bacteriana para procedimientos generales.', N'Caja x50', 14, 15, 16.00, 1),
    (N'Resina compuesta fotopolimerizable A2', N'Material restaurador estético universal para cavidades anteriores y posteriores.', N'Jeringa 4g', 18, 8, 135.00, 1),
    (N'Ácido grabador fosfórico al 37%', N'Gel acondicionador de esmalte y dentina previo a la aplicación de adhesivo.', N'Jeringa 3g', 12, 6, 32.00, 1),
    (N'Adhesivo dental universal de quinta generación', N'Sistema adhesivo fotopolimerizable para restauraciones directas e indirectas.', N'Frasco 5ml', 6, 5, 148.00, 1),
    (N'Cartuchos de anestesia lidocaína 2% con epinefrina', N'Solución anestésica local inyectable en cartuchos estériles para uso odontológico.', N'Caja x50', 9, 10, 92.00, 1),
    (N'Agujas dentales cortas 30G', N'Agujas estériles descartables para infiltración anestésica en consultorio.', N'Caja x100', 11, 6, 38.00, 1),
    (N'Conos de gutapercha estandarizados #15-#40', N'Material de obturación radicular para tratamientos endodónticos.', N'Caja x120', 8, 5, 44.00, 1),
    (N'Hipoclorito de sodio al 5.25%', N'Solución irrigante antimicrobiana y disolvente de tejido orgánico para conductos.', N'Bidón 1L', 4, 3, 24.00, 1),
    (N'Hilos de sutura seda negra 3-0 con aguja', N'Sutura no reabsorbible para cirugía oral, exodoncias y procedimientos periodontales.', N'Caja x12', 7, 6, 68.00, 1),
    (N'Alginato cromático de fraguado rápido', N'Material de impresión irreversible para modelos de estudio, diagnóstico y ortodoncia.', N'Bolsa 450g', 16, 8, 42.00, 1),
    (N'Rollos de algodón dental absorbente', N'Cilindros de algodón prensado para aislamiento relativo y control de humedad.', N'Paquete x1000', 22, 10, 29.00, 1),
    (N'Eyector de saliva descartable', N'Cánulas flexibles de aspiración para mantener el campo operatorio seco.', N'Bolsa x100', 19, 12, 18.50, 1),
    (N'Barniz de fluoruro de sodio al 5%', N'Barniz remineralizante en dosis unitarias para prevención de caries e hipersensibilidad.', N'Caja x50', 3, 5, 115.00, 0),
    (N'Cemento de ionómero de vidrio para restauración', N'Material de liberación continua de flúor para restauraciones intermedias y odontopediatría.', N'Kit', 2, 4, 96.00, 0);
GO







USE [smilebd];
GO

DECLARE @Mat TABLE (Idx INT PRIMARY KEY, Id INT);
INSERT INTO @Mat (Idx, Id)
SELECT ROW_NUMBER() OVER (ORDER BY [Id] ASC), [Id]
FROM [dbo].[Materiales]
ORDER BY [Id] ASC;

DECLARE @TotalMat INT = (SELECT COUNT(*) FROM @Mat);

IF @TotalMat < 1
BEGIN
    THROW 50002, 'Debe existir al menos 1 material registrado en [dbo].[Materiales] antes de insertar movimientos.', 1;
END;

WITH SemillaMovimientos (
    Nro, MIdx, Tipo, Cantidad, Fecha, Motivo, UsuarioResponsable
) AS (
    SELECT 1,  1,  N'Entrada', 50, '2026-10-02 08:30:00', N'Compra inicial de insumos de bioseguridad', N'admin.smile' UNION ALL
    SELECT 2,  1,  N'Salida',   5, '2026-10-10 11:15:00', N'Consumo en consulta odontológica general', N'recepcion.smile' UNION ALL
    SELECT 3,  2,  N'Entrada', 20, '2026-10-03 09:00:00', N'Reposición mensual de mascarillas quirúrgicas', N'admin.smile' UNION ALL
    SELECT 4,  2,  N'Salida',   6, '2026-10-14 16:20:00', N'Atención clínica diaria en consultorio 1', N'asistente1.smile' UNION ALL
    SELECT 5,  3,  N'Entrada', 24, '2026-10-05 10:00:00', N'Ingreso de resinas compuestas por proveedor', N'admin.smile' UNION ALL
    SELECT 6,  3,  N'Salida',   6, '2026-10-18 14:45:00', N'Restauraciones estéticas directas (piezas 16 y 26)', N'asistente1.smile' UNION ALL
    SELECT 7,  4,  N'Entrada', 15, '2026-10-06 09:20:00', N'Compra de ácido grabador fosfórico', N'admin.smile' UNION ALL
    SELECT 8,  4,  N'Salida',   3, '2026-10-20 12:10:00', N'Uso en adhesión de carillas y resinas', N'asistente2.smile' UNION ALL
    SELECT 9,  5,  N'Entrada', 10, '2026-10-07 15:00:00', N'Abastecimiento de adhesivo dental universal', N'admin.smile' UNION ALL
    SELECT 10, 5,  N'Salida',   4, '2026-10-23 17:00:00', N'Consumo acumulado en procedimientos restauradores', N'asistente2.smile' UNION ALL
    SELECT 11, 6,  N'Entrada', 15, '2026-10-08 08:40:00', N'Ingreso de cartuchos de anestesia local', N'admin.smile' UNION ALL
    SELECT 12, 6,  N'Salida',   6, '2026-10-26 10:30:00', N'Exodoncias simples y cirugía oral menor', N'asistente1.smile' UNION ALL
    SELECT 13, 7,  N'Entrada', 16, '2026-10-09 09:15:00', N'Reposición de agujas dentales cortas 30G', N'admin.smile' UNION ALL
    SELECT 14, 7,  N'Salida',   5, '2026-10-29 13:50:00', N'Consumo en infiltraciones anestésicas', N'recepcion.smile' UNION ALL
    SELECT 15, 8,  N'Entrada', 12, '2026-10-12 11:00:00', N'Compra de conos de gutapercha endodónticos', N'admin.smile' UNION ALL
    SELECT 16, 8,  N'Salida',   4, '2026-11-04 15:20:00', N'Endodoncias unirradiculares y multirradiculares', N'asistente2.smile' UNION ALL
    SELECT 17, 9,  N'Entrada',  8, '2026-11-02 08:50:00', N'Ingreso de hipoclorito de sodio para irrigación', N'admin.smile' UNION ALL
    SELECT 18, 9,  N'Salida',   4, '2026-11-11 16:05:00', N'Desinfección de conductos radiculares', N'asistente2.smile' UNION ALL
    SELECT 19, 10, N'Entrada', 12, '2026-11-05 10:40:00', N'Compra de suturas seda negra 3-0', N'admin.smile' UNION ALL
    SELECT 20, 10, N'Salida',   5, '2026-11-16 12:30:00', N'Cirugías de tercera molar y controles', N'asistente1.smile' UNION ALL
    SELECT 21, 11, N'Entrada', 22, '2026-11-09 09:10:00', N'Ingreso de alginato cromático para impresiones', N'admin.smile' UNION ALL
    SELECT 22, 11, N'Salida',   6, '2026-11-20 14:00:00', N'Toma de modelos para férulas y ortodoncia', N'recepcion.smile' UNION ALL
    SELECT 23, 12, N'Entrada', 30, '2026-11-12 08:25:00', N'Reposición de rollos de algodón absorbente', N'admin.smile' UNION ALL
    SELECT 24, 12, N'Salida',   8, '2026-11-25 11:45:00', N'Aislamiento relativo en consultas diarias', N'asistente1.smile' UNION ALL
    SELECT 25, 13, N'Entrada', 25, '2026-11-17 10:05:00', N'Ingreso de eyectores de saliva descartables', N'admin.smile' UNION ALL
    SELECT 26, 13, N'Salida',   6, '2026-12-02 15:10:00', N'Profilaxis y destartraje en consultorio 2', N'asistente2.smile' UNION ALL
    SELECT 27, 14, N'Entrada',  6, '2026-11-18 09:30:00', N'Compra de barniz fluorado preventivo', N'admin.smile' UNION ALL
    SELECT 28, 14, N'Salida',   3, '2026-12-07 10:50:00', N'Ajuste por baja de lote vencido/inactivo', N'admin.smile' UNION ALL
    SELECT 29, 15, N'Entrada',  5, '2026-11-19 14:15:00', N'Ingreso de cemento de ionómero de vidrio', N'admin.smile' UNION ALL
    SELECT 30, 15, N'Salida',   3, '2026-12-14 16:40:00', N'Regularización de inventario de material inactivo', N'admin.smile'
)
INSERT INTO [dbo].[MovimientosInventario] (
    [MaterialId],
    [Tipo],
    [Cantidad],
    [Fecha],
    [Motivo],
    [UsuarioResponsable]
)
SELECT
    m.Id,
    s.Tipo,
    s.Cantidad,
    CAST(s.Fecha AS DATETIME2(7)),
    s.Motivo,
    s.UsuarioResponsable
FROM SemillaMovimientos AS s
INNER JOIN @Mat AS m
    ON m.Idx = ((s.MIdx - 1) % @TotalMat) + 1
ORDER BY s.Nro;
GO

*/