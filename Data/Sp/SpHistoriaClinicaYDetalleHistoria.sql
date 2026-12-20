-- =============================================================
-- STORED PROCEDURES: HISTORIAS CLÍNICAS (SmileTech)
-- =============================================================

CREATE PROCEDURE [dbo].[sp_listar_historia_paginados]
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
        h.[Id],
        h.[PacienteId],
        ISNULL(pa.[Nombres] + N' ' + pa.[Apellidos], N'(Paciente eliminado)') AS [PacienteNombre],
        h.[CitaId],
        h.[Fecha],
        ISNULL(h.[MotivoConsulta], N'') AS [MotivoConsulta],
        ISNULL(h.[Diagnostico], N'') AS [Diagnostico],
        h.[OdontologoId],
        ISNULL(h.[NombreOdontologo], N'') AS [NombreOdontologo]
    FROM [dbo].[HistoriasClinicas] h
    LEFT JOIN [dbo].[Pacientes] pa ON h.[PacienteId] = pa.[Id]
    ORDER BY h.[Fecha] DESC, h.[Id] DESC
    OFFSET @inicio ROWS
    FETCH NEXT @pageSize ROWS ONLY;

    SELECT COUNT(*) AS [TotalRegistros] FROM [dbo].[HistoriasClinicas];
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_id_historia]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Cabecera
    SELECT
        h.[Id],
        h.[PacienteId],
        ISNULL(pa.[Nombres] + N' ' + pa.[Apellidos], N'(Paciente eliminado)') AS [PacienteNombre],
        h.[CitaId],
        h.[Fecha],
        ISNULL(h.[MotivoConsulta], N'') AS [MotivoConsulta],
        ISNULL(h.[Diagnostico], N'') AS [Diagnostico],
        ISNULL(h.[TratamientoRealizado], N'') AS [TratamientoRealizado],
        ISNULL(h.[Observaciones], N'') AS [Observaciones],
        ISNULL(h.[Recomendaciones], N'') AS [Recomendaciones],
        h.[OdontologoId],
        ISNULL(h.[NombreOdontologo], N'') AS [NombreOdontologo]
    FROM [dbo].[HistoriasClinicas] h
    LEFT JOIN [dbo].[Pacientes] pa ON h.[PacienteId] = pa.[Id]
    WHERE h.[Id] = @Id;

    -- 2. Detalles
    SELECT
        d.[Id],
        d.[HistoriaClinicaId],
        ISNULL(d.[Procedimiento], N'') AS [Procedimiento],
        ISNULL(d.[PiezaDental], N'') AS [PiezaDental],
        ISNULL(d.[Observacion], N'') AS [Observacion],
        d.[Precio]
    FROM [dbo].[DetallesHistoria] d
    WHERE d.[HistoriaClinicaId] = @Id
    ORDER BY d.[Id] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_agregar_historia]
    @PacienteId           INT,
    @CitaId               INT = NULL,
    @Fecha                DATETIME2,
    @MotivoConsulta       NVARCHAR(MAX),
    @Diagnostico          NVARCHAR(MAX),
    @TratamientoRealizado NVARCHAR(MAX),
    @Observaciones        NVARCHAR(MAX),
    @Recomendaciones      NVARCHAR(MAX),
    @OdontologoId         INT,
    @NombreOdontologo     NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Pacientes] WHERE [Id] = @PacienteId)
        THROW 50001, 'El paciente indicado no existe.', 1;

    INSERT INTO [dbo].[HistoriasClinicas]
    ([PacienteId], [CitaId], [Fecha], [MotivoConsulta], [Diagnostico],
     [TratamientoRealizado], [Observaciones], [Recomendaciones],
     [OdontologoId], [NombreOdontologo])
    VALUES
    (@PacienteId, @CitaId, @Fecha, @MotivoConsulta, @Diagnostico,
     @TratamientoRealizado, @Observaciones, @Recomendaciones,
     @OdontologoId, @NombreOdontologo);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [Id];
END;
GO


CREATE PROCEDURE [dbo].[sp_editar_historia]
    @Id                   INT,
    @PacienteId           INT,
    @CitaId               INT = NULL,
    @Fecha                DATETIME2,
    @MotivoConsulta       NVARCHAR(MAX),
    @Diagnostico          NVARCHAR(MAX),
    @TratamientoRealizado NVARCHAR(MAX),
    @Observaciones        NVARCHAR(MAX),
    @Recomendaciones      NVARCHAR(MAX),
    @OdontologoId         INT,
    @NombreOdontologo     NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[HistoriasClinicas]
    SET [PacienteId]           = @PacienteId,
        [CitaId]               = @CitaId,
        [Fecha]                = @Fecha,
        [MotivoConsulta]       = @MotivoConsulta,
        [Diagnostico]          = @Diagnostico,
        [TratamientoRealizado] = @TratamientoRealizado,
        [Observaciones]        = @Observaciones,
        [Recomendaciones]      = @Recomendaciones,
        [OdontologoId]         = @OdontologoId,
        [NombreOdontologo]     = @NombreOdontologo
    WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_eliminar_historia]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[HistoriasClinicas] WHERE [Id] = @Id;
END;
GO


-- ---------- DETALLES INDIVIDUALES ----------

CREATE PROCEDURE [dbo].[sp_listar_detalle_historia_por_historia]
    @HistoriaClinicaId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.[Id],
        d.[HistoriaClinicaId],
        ISNULL(d.[Procedimiento], N'') AS [Procedimiento],
        ISNULL(d.[PiezaDental], N'') AS [PiezaDental],
        ISNULL(d.[Observacion], N'') AS [Observacion],
        d.[Precio]
    FROM [dbo].[DetallesHistoria] d
    WHERE d.[HistoriaClinicaId] = @HistoriaClinicaId
    ORDER BY d.[Id] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_detalle_historia]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.[Id],
        d.[HistoriaClinicaId],
        ISNULL(d.[Procedimiento], N'') AS [Procedimiento],
        ISNULL(d.[PiezaDental], N'') AS [PiezaDental],
        ISNULL(d.[Observacion], N'') AS [Observacion],
        d.[Precio]
    FROM [dbo].[DetallesHistoria] d
    WHERE d.[Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_agregar_detalle_historia]
    @HistoriaClinicaId INT,
    @Procedimiento     NVARCHAR(MAX),
    @PiezaDental       NVARCHAR(MAX),
    @Observacion       NVARCHAR(MAX),
    @Precio            DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[HistoriasClinicas] WHERE [Id] = @HistoriaClinicaId)
        THROW 50001, 'La historia clínica indicada no existe.', 1;

    INSERT INTO [dbo].[DetallesHistoria]
    ([HistoriaClinicaId], [Procedimiento], [PiezaDental], [Observacion], [Precio])
    VALUES
    (@HistoriaClinicaId, @Procedimiento, @PiezaDental, @Observacion, @Precio);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [Id];
END;
GO


CREATE PROCEDURE [dbo].[sp_editar_detalle_historia]
    @Id            INT,
    @Procedimiento NVARCHAR(MAX),
    @PiezaDental   NVARCHAR(MAX),
    @Observacion   NVARCHAR(MAX),
    @Precio        DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[DetallesHistoria]
    SET [Procedimiento] = @Procedimiento,
        [PiezaDental]   = @PiezaDental,
        [Observacion]   = @Observacion,
        [Precio]        = @Precio
    WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_eliminar_detalle_historia]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[DetallesHistoria] WHERE [Id] = @Id;
END;
GO


-- Combos
CREATE PROCEDURE [dbo].[sp_listar_paciente_combo]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [Id], [Nombres] + N' ' + [Apellidos] AS [NombreCompleto]
    FROM [dbo].[Pacientes]
    ORDER BY [Nombres], [Apellidos];
END;
GO


CREATE PROCEDURE [dbo].[sp_listar_odontologo_combo]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT o.[Id],
           ISNULL(o.[Nombres] + N' ' + o.[Apellidos], N'Odontólogo #' + CAST(o.[Id] AS NVARCHAR(10))) AS [NombreCompleto]
    FROM [dbo].[Odontologos] o
    ORDER BY o.[Nombres], o.[Apellidos];
END;
GO