-- =============================================================
-- STORED PROCEDURES: PAGOS (SmileTech)
-- =============================================================

CREATE PROCEDURE [dbo].[sp_listar_pago_paginados]
(
    @page     INT = 1,
    @pageSize INT = 5
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @page < 1 SET @page = 1;
    IF @pageSize < 1 SET @pageSize = 5;

    DECLARE @inicio INT = (@page - 1) * @pageSize;

    SELECT
        p.[Id],
        p.[PacienteId],
        ISNULL(pa.[Nombres] + N' ' + pa.[Apellidos], N'(Paciente eliminado)') AS [PacienteNombre],
        p.[CitaId],
        p.[Fecha],
        ISNULL(p.[MetodoPago], N'') AS [MetodoPago],
        p.[Total],
        p.[MontoPagado],
        p.[Saldo],
        p.[Estado],
        ISNULL(p.[Observaciones], N'') AS [Observaciones]
    FROM [dbo].[Pagos] p
    LEFT JOIN [dbo].[Pacientes] pa ON p.[PacienteId] = pa.[Id]
    ORDER BY p.[Fecha] DESC, p.[Id] DESC
    OFFSET @inicio ROWS
    FETCH NEXT @pageSize ROWS ONLY;

    SELECT COUNT(*) AS [TotalRegistros] FROM [dbo].[Pagos];
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_id_pago]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Cabecera
    SELECT
        p.[Id],
        p.[PacienteId],
        ISNULL(pa.[Nombres] + N' ' + pa.[Apellidos], N'(Paciente eliminado)') AS [PacienteNombre],
        p.[CitaId],
        p.[Fecha],
        ISNULL(p.[MetodoPago], N'') AS [MetodoPago],
        p.[Total],
        p.[MontoPagado],
        p.[Saldo],
        p.[Estado],
        ISNULL(p.[Observaciones], N'') AS [Observaciones]
    FROM [dbo].[Pagos] p
    LEFT JOIN [dbo].[Pacientes] pa ON p.[PacienteId] = pa.[Id]
    WHERE p.[Id] = @Id;

    -- 2. Detalles
    SELECT
        d.[Id],
        d.[PagoId],
        ISNULL(d.[Concepto], N'') AS [Concepto],
        d.[TratamientoId],
        ISNULL(t.[Nombre], N'') AS [TratamientoNombre],
        d.[Cantidad],
        d.[PrecioUnitario],
        d.[Subtotal]
    FROM [dbo].[DetallesPago] d
    LEFT JOIN [dbo].[Tratamientos] t ON d.[TratamientoId] = t.[Id]
    WHERE d.[PagoId] = @Id
    ORDER BY d.[Id] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_agregar_pago]
    @PacienteId    INT,
    @CitaId        INT = NULL,
    @Fecha         DATETIME2,
    @MetodoPago    NVARCHAR(MAX),
    @Total         DECIMAL(10,2),
    @MontoPagado   DECIMAL(10,2),
    @Saldo         DECIMAL(10,2),
    @Estado        NVARCHAR(MAX),
    @Observaciones NVARCHAR(MAX),
    @DetallesJson  NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Pacientes] WHERE [Id] = @PacienteId)
        THROW 50001, N'El paciente indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO [dbo].[Pagos]
        ([PacienteId], [CitaId], [Fecha], [MetodoPago], [Total], [MontoPagado], [Saldo], [Estado], [Observaciones])
        VALUES
        (@PacienteId, @CitaId, @Fecha, @MetodoPago, @Total, @MontoPagado, @Saldo, @Estado, @Observaciones);

        DECLARE @PagoId INT = CAST(SCOPE_IDENTITY() AS INT);

        IF @DetallesJson IS NOT NULL AND LEN(LTRIM(RTRIM(@DetallesJson))) > 0
        BEGIN
            INSERT INTO [dbo].[DetallesPago]
            ([PagoId], [Concepto], [TratamientoId], [Cantidad], [PrecioUnitario], [Subtotal])
            SELECT
                @PagoId,
                ISNULL(JSON_VALUE(j.value, '$.Concepto'), N''),
                TRY_CAST(JSON_VALUE(j.value, '$.TratamientoId') AS INT),
                ISNULL(TRY_CAST(JSON_VALUE(j.value, '$.Cantidad') AS INT), 1),
                ISNULL(TRY_CAST(JSON_VALUE(j.value, '$.PrecioUnitario') AS DECIMAL(10,2)), 0),
                ISNULL(TRY_CAST(JSON_VALUE(j.value, '$.Subtotal') AS DECIMAL(10,2)), 0)
            FROM OPENJSON(@DetallesJson) j;
        END;

        COMMIT TRANSACTION;

        SELECT @PagoId AS [Id];
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO


CREATE PROCEDURE [dbo].[sp_editar_pago]
    @Id            INT,
    @PacienteId    INT,
    @CitaId        INT = NULL,
    @Fecha         DATETIME2,
    @MetodoPago    NVARCHAR(MAX),
    @Total         DECIMAL(10,2),
    @MontoPagado   DECIMAL(10,2),
    @Saldo         DECIMAL(10,2),
    @Estado        NVARCHAR(MAX),
    @Observaciones NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Pagos]
    SET [PacienteId]    = @PacienteId,
        [CitaId]        = @CitaId,
        [Fecha]         = @Fecha,
        [MetodoPago]    = @MetodoPago,
        [Total]         = @Total,
        [MontoPagado]   = @MontoPagado,
        [Saldo]         = @Saldo,
        [Estado]        = @Estado,
        [Observaciones] = @Observaciones
    WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_cambiar_estado_pago]
    @Id     INT,
    @Estado NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE [dbo].[Pagos] SET [Estado] = @Estado WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_eliminar_pago]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[Pagos] WHERE [Id] = @Id;
END;
GO


-- ---------- DETALLES INDIVIDUALES ----------

CREATE PROCEDURE [dbo].[sp_listar_detalle_pago_por_pago]
    @PagoId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.[Id],
        d.[PagoId],
        ISNULL(d.[Concepto], N'') AS [Concepto],
        d.[TratamientoId],
        ISNULL(t.[Nombre], N'') AS [TratamientoNombre],
        d.[Cantidad],
        d.[PrecioUnitario],
        d.[Subtotal]
    FROM [dbo].[DetallesPago] d
    LEFT JOIN [dbo].[Tratamientos] t ON d.[TratamientoId] = t.[Id]
    WHERE d.[PagoId] = @PagoId
    ORDER BY d.[Id] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_detalle_pago]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.[Id],
        d.[PagoId],
        ISNULL(d.[Concepto], N'') AS [Concepto],
        d.[TratamientoId],
        ISNULL(t.[Nombre], N'') AS [TratamientoNombre],
        d.[Cantidad],
        d.[PrecioUnitario],
        d.[Subtotal]
    FROM [dbo].[DetallesPago] d
    LEFT JOIN [dbo].[Tratamientos] t ON d.[TratamientoId] = t.[Id]
    WHERE d.[Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_agregar_detalle_pago]
    @PagoId         INT,
    @Concepto       NVARCHAR(MAX),
    @TratamientoId  INT = NULL,
    @Cantidad       INT,
    @PrecioUnitario DECIMAL(10,2),
    @Subtotal       DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Pagos] WHERE [Id] = @PagoId)
        THROW 50001, N'El pago indicado no existe.', 1;

    IF @Cantidad <= 0
        THROW 50002, N'La cantidad debe ser mayor a cero.', 1;

    INSERT INTO [dbo].[DetallesPago]
    ([PagoId], [Concepto], [TratamientoId], [Cantidad], [PrecioUnitario], [Subtotal])
    VALUES
    (@PagoId, @Concepto, @TratamientoId, @Cantidad, @PrecioUnitario, @Subtotal);

    DECLARE @NuevoId INT = CAST(SCOPE_IDENTITY() AS INT);

    -- Recalcular totales del pago
    EXEC [dbo].[sp_recalcular_totales_pago] @PagoId;

    SELECT @NuevoId AS [Id];
END;
GO


CREATE PROCEDURE [dbo].[sp_editar_detalle_pago]
    @Id             INT,
    @Concepto       NVARCHAR(MAX),
    @TratamientoId  INT = NULL,
    @Cantidad       INT,
    @PrecioUnitario DECIMAL(10,2),
    @Subtotal       DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Cantidad <= 0
        THROW 50002, N'La cantidad debe ser mayor a cero.', 1;

    DECLARE @PagoId INT;
    SELECT @PagoId = [PagoId] FROM [dbo].[DetallesPago] WHERE [Id] = @Id;

    IF @PagoId IS NULL
        THROW 50003, N'El detalle indicado no existe.', 1;

    UPDATE [dbo].[DetallesPago]
    SET [Concepto]       = @Concepto,
        [TratamientoId]  = @TratamientoId,
        [Cantidad]       = @Cantidad,
        [PrecioUnitario] = @PrecioUnitario,
        [Subtotal]       = @Subtotal
    WHERE [Id] = @Id;

    EXEC [dbo].[sp_recalcular_totales_pago] @PagoId;
END;
GO


CREATE PROCEDURE [dbo].[sp_eliminar_detalle_pago]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @PagoId INT;
    SELECT @PagoId = [PagoId] FROM [dbo].[DetallesPago] WHERE [Id] = @Id;

    IF @PagoId IS NULL
        THROW 50003, N'El detalle indicado no existe.', 1;

    DELETE FROM [dbo].[DetallesPago] WHERE [Id] = @Id;

    EXEC [dbo].[sp_recalcular_totales_pago] @PagoId;
END;
GO


-- Recalcular totales del pago
CREATE PROCEDURE [dbo].[sp_recalcular_totales_pago]
    @PagoId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Total DECIMAL(10,2) = ISNULL((
        SELECT SUM([Subtotal]) FROM [dbo].[DetallesPago] WHERE [PagoId] = @PagoId
    ), 0);

    UPDATE [dbo].[Pagos]
    SET [Total] = @Total,
        [Saldo] = @Total - [MontoPagado],
        [Estado] = CASE
            WHEN [MontoPagado] >= @Total THEN N'Pagado'
            WHEN [MontoPagado] > 0 THEN N'Pendiente'
            ELSE N'Pendiente'
        END
    WHERE [Id] = @PagoId;
END;
GO



GO