-- =============================================================
-- STORED PROCEDURES: ODONTOGRAMAS (SmileTech)
-- =============================================================

CREATE PROCEDURE [dbo].[sp_listar_odontograma_paginados]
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
        o.[Id],
        o.[PacienteId],
        ISNULL(pa.[Nombres] + N' ' + pa.[Apellidos], N'(Paciente eliminado)') AS [PacienteNombre],
        o.[Fecha],
        ISNULL(o.[Observaciones], N'') AS [Observaciones],
        (SELECT COUNT(*) FROM [dbo].[PiezasDentales] p WHERE p.[OdontogramaId] = o.[Id]) AS [TotalPiezas]
    FROM [dbo].[Odontogramas] o
    LEFT JOIN [dbo].[Pacientes] pa ON o.[PacienteId] = pa.[Id]
    ORDER BY o.[Fecha] DESC, o.[Id] DESC
    OFFSET @inicio ROWS
    FETCH NEXT @pageSize ROWS ONLY;

    SELECT COUNT(*) AS [TotalRegistros] FROM [dbo].[Odontogramas];
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_id_odontograma]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Cabecera
    SELECT
        o.[Id],
        o.[PacienteId],
        ISNULL(pa.[Nombres] + N' ' + pa.[Apellidos], N'(Paciente eliminado)') AS [PacienteNombre],
        o.[Fecha],
        ISNULL(o.[Observaciones], N'') AS [Observaciones]
    FROM [dbo].[Odontogramas] o
    LEFT JOIN [dbo].[Pacientes] pa ON o.[PacienteId] = pa.[Id]
    WHERE o.[Id] = @Id;

    -- 2. Piezas
    SELECT
        p.[Id],
        p.[OdontogramaId],
        ISNULL(p.[NumeroPieza], N'') AS [NumeroPieza],
        ISNULL(p.[Estado], N'') AS [Estado],
        ISNULL(p.[Superficies], N'') AS [Superficies],
        ISNULL(p.[Observaciones], N'') AS [Observaciones]
    FROM [dbo].[PiezasDentales] p
    WHERE p.[OdontogramaId] = @Id
    ORDER BY p.[Id] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_agregar_odontograma]
    @PacienteId    INT,
    @Fecha         DATETIME2,
    @Observaciones NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Pacientes] WHERE [Id] = @PacienteId)
        THROW 50001, N'El paciente indicado no existe.', 1;

    INSERT INTO [dbo].[Odontogramas]
    ([PacienteId], [Fecha], [Observaciones])
    VALUES
    (@PacienteId, @Fecha, @Observaciones);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [Id];
END;
GO


CREATE PROCEDURE [dbo].[sp_editar_odontograma]
    @Id            INT,
    @PacienteId    INT,
    @Fecha         DATETIME2,
    @Observaciones NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Pacientes] WHERE [Id] = @PacienteId)
        THROW 50001, N'El paciente indicado no existe.', 1;

    UPDATE [dbo].[Odontogramas]
    SET [PacienteId]    = @PacienteId,
        [Fecha]         = @Fecha,
        [Observaciones] = @Observaciones
    WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_eliminar_odontograma]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[Odontogramas] WHERE [Id] = @Id;
END;
GO


-- ---------- PIEZAS DENTALES ----------

CREATE PROCEDURE [dbo].[sp_listar_piezas_por_odontograma]
    @OdontogramaId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.[Id],
        p.[OdontogramaId],
        ISNULL(p.[NumeroPieza], N'') AS [NumeroPieza],
        ISNULL(p.[Estado], N'') AS [Estado],
        ISNULL(p.[Superficies], N'') AS [Superficies],
        ISNULL(p.[Observaciones], N'') AS [Observaciones]
    FROM [dbo].[PiezasDentales] p
    WHERE p.[OdontogramaId] = @OdontogramaId
    ORDER BY p.[Id] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_pieza_dental]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.[Id],
        p.[OdontogramaId],
        ISNULL(p.[NumeroPieza], N'') AS [NumeroPieza],
        ISNULL(p.[Estado], N'') AS [Estado],
        ISNULL(p.[Superficies], N'') AS [Superficies],
        ISNULL(p.[Observaciones], N'') AS [Observaciones]
    FROM [dbo].[PiezasDentales] p
    WHERE p.[Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_agregar_pieza_dental]
    @OdontogramaId INT,
    @NumeroPieza   NVARCHAR(MAX),
    @Estado        NVARCHAR(MAX),
    @Superficies   NVARCHAR(MAX),
    @Observaciones NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Odontogramas] WHERE [Id] = @OdontogramaId)
        THROW 50001, N'El odontograma indicado no existe.', 1;

    IF EXISTS (SELECT 1 FROM [dbo].[PiezasDentales]
               WHERE [OdontogramaId] = @OdontogramaId AND [NumeroPieza] = @NumeroPieza)
        THROW 50002, N'Ya existe una pieza con ese número en el odontograma.', 1;

    INSERT INTO [dbo].[PiezasDentales]
    ([OdontogramaId], [NumeroPieza], [Estado], [Superficies], [Observaciones])
    VALUES
    (@OdontogramaId, @NumeroPieza, @Estado, @Superficies, @Observaciones);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [Id];
END;
GO


CREATE PROCEDURE [dbo].[sp_editar_pieza_dental]
    @Id            INT,
    @NumeroPieza   NVARCHAR(MAX),
    @Estado        NVARCHAR(MAX),
    @Superficies   NVARCHAR(MAX),
    @Observaciones NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[PiezasDentales]
    SET [NumeroPieza]   = @NumeroPieza,
        [Estado]        = @Estado,
        [Superficies]   = @Superficies,
        [Observaciones] = @Observaciones
    WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_eliminar_pieza_dental]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[PiezasDentales] WHERE [Id] = @Id;
END;
GO


-- Combo de pacientes
CREATE PROCEDURE [dbo].[sp_listar_paciente_combo]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [Id], [Nombres] + N' ' + [Apellidos] AS [NombreCompleto]
    FROM [dbo].[Pacientes]
    ORDER BY [Nombres], [Apellidos];
END;
GO