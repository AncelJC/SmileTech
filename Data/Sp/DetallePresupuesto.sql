-- =============================================================
-- STORED PROCEDURES: PRESUPUESTO DETALLE (SmileTech)
-- =============================================================
/*
CREATE OR ALTER PROCEDURE [dbo].[sp_listar_presupuesto_detalle_por_presupuesto]
    @PresupuestoId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.[Id],
        d.[PresupuestoId],
        ISNULL(d.[Descripcion], N'') AS [Descripcion],
        d.[TratamientoId],
        ISNULL(t.[Nombre], N'') AS [TratamientoNombre],
        d.[Cantidad],
        d.[PrecioUnitario],
        d.[Subtotal]
    FROM [dbo].[PresupuestoDetalle] d
    LEFT JOIN [dbo].[Tratamientos] t ON d.[TratamientoId] = t.[Id]
    WHERE d.[PresupuestoId] = @PresupuestoId
    ORDER BY d.[Id] ASC;
END;
GO


CREATE OR ALTER PROCEDURE [dbo].[sp_obtener_presupuesto_detalle]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.[Id],
        d.[PresupuestoId],
        ISNULL(d.[Descripcion], N'') AS [Descripcion],
        d.[TratamientoId],
        ISNULL(t.[Nombre], N'') AS [TratamientoNombre],
        d.[Cantidad],
        d.[PrecioUnitario],
        d.[Subtotal]
    FROM [dbo].[PresupuestoDetalle] d
    LEFT JOIN [dbo].[Tratamientos] t ON d.[TratamientoId] = t.[Id]
    WHERE d.[Id] = @Id;
END;
GO


CREATE OR ALTER PROCEDURE [dbo].[sp_agregar_presupuesto_detalle]
    @PresupuestoId  INT,
    @Descripcion    NVARCHAR(MAX),
    @TratamientoId  INT = NULL,
    @Cantidad       INT,
    @PrecioUnitario DECIMAL(10,2),
    @Subtotal       DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Presupuestos] WHERE [Id] = @PresupuestoId)
        THROW 50001, 'El presupuesto indicado no existe.', 1;

    IF @Cantidad <= 0
        THROW 50002, 'La cantidad debe ser mayor a cero.', 1;

    DECLARE @SubtotalCalculado DECIMAL(10,2) =
        CASE WHEN @Subtotal > 0 THEN @Subtotal ELSE CAST(@Cantidad * @PrecioUnitario AS DECIMAL(10,2)) END;

    INSERT INTO [dbo].[PresupuestoDetalle]
    ([PresupuestoId], [Descripcion], [TratamientoId], [Cantidad], [PrecioUnitario], [Subtotal])
    VALUES
    (@PresupuestoId, @Descripcion, @TratamientoId, @Cantidad, @PrecioUnitario, @SubtotalCalculado);

    DECLARE @NuevoId INT = SCOPE_IDENTITY();

    -- Recalcular total del presupuesto
    UPDATE [dbo].[Presupuestos]
    SET [Total] = ISNULL((
        SELECT SUM([Subtotal])
        FROM [dbo].[PresupuestoDetalle]
        WHERE [PresupuestoId] = @PresupuestoId
    ), 0)
    WHERE [Id] = @PresupuestoId;

    SELECT @NuevoId AS [Id];
END;
GO


CREATE OR ALTER PROCEDURE [dbo].[sp_editar_presupuesto_detalle]
    @Id             INT,
    @Descripcion    NVARCHAR(MAX),
    @TratamientoId  INT = NULL,
    @Cantidad       INT,
    @PrecioUnitario DECIMAL(10,2),
    @Subtotal       DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Cantidad <= 0
        THROW 50002, 'La cantidad debe ser mayor a cero.', 1;

    DECLARE @PresupuestoId INT;
    SELECT @PresupuestoId = [PresupuestoId] FROM [dbo].[PresupuestoDetalle] WHERE [Id] = @Id;

    IF @PresupuestoId IS NULL
        THROW 50003, 'El detalle indicado no existe.', 1;

    DECLARE @SubtotalCalculado DECIMAL(10,2) =
        CASE WHEN @Subtotal > 0 THEN @Subtotal ELSE CAST(@Cantidad * @PrecioUnitario AS DECIMAL(10,2)) END;

    UPDATE [dbo].[PresupuestoDetalle]
    SET [Descripcion]    = @Descripcion,
        [TratamientoId]  = @TratamientoId,
        [Cantidad]       = @Cantidad,
        [PrecioUnitario] = @PrecioUnitario,
        [Subtotal]       = @SubtotalCalculado
    WHERE [Id] = @Id;

    -- Recalcular total del presupuesto
    UPDATE [dbo].[Presupuestos]
    SET [Total] = ISNULL((
        SELECT SUM([Subtotal])
        FROM [dbo].[PresupuestoDetalle]
        WHERE [PresupuestoId] = @PresupuestoId
    ), 0)
    WHERE [Id] = @PresupuestoId;
END;
GO


CREATE OR ALTER PROCEDURE [dbo].[sp_eliminar_presupuesto_detalle]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @PresupuestoId INT;
    SELECT @PresupuestoId = [PresupuestoId] FROM [dbo].[PresupuestoDetalle] WHERE [Id] = @Id;

    IF @PresupuestoId IS NULL
        THROW 50003, 'El detalle indicado no existe.', 1;

    DELETE FROM [dbo].[PresupuestoDetalle] WHERE [Id] = @Id;

    -- Recalcular total del presupuesto
    UPDATE [dbo].[Presupuestos]
    SET [Total] = ISNULL((
        SELECT SUM([Subtotal])
        FROM [dbo].[PresupuestoDetalle]
        WHERE [PresupuestoId] = @PresupuestoId
    ), 0)
    WHERE [Id] = @PresupuestoId;
END;
GO


-- Recalcular total manualmente (útil si algo queda desfasado)
CREATE OR ALTER PROCEDURE [dbo].[sp_recalcular_total_presupuesto]
    @PresupuestoId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Presupuestos]
    SET [Total] = ISNULL((
        SELECT SUM([Subtotal])
        FROM [dbo].[PresupuestoDetalle]
        WHERE [PresupuestoId] = @PresupuestoId
    ), 0)
    WHERE [Id] = @PresupuestoId;
END;
GO


-- Lista de tratamientos activos (para combo)
CREATE OR ALTER PROCEDURE [dbo].[sp_listar_tratamiento_activos]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [Id], [Nombre], [Precio], [DuracionMinutos]
    FROM [dbo].[Tratamientos]
    WHERE [Activo] = 1
    ORDER BY [Nombre];
END;
GO

*/