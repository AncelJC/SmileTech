
/* =====================================================
   1. LISTAR PRESUPUESTOS PAGINADOS
   ===================================================== */
CREATE PROCEDURE dbo.sp_listar_presupuestos_paginados
(
    @Page           INT = 1,
    @PageSize       INT = 5,
    @Buscar         NVARCHAR(150) = NULL,
    @Estado         NVARCHAR(50) = NULL,
    @TotalRegistros INT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Page < 1 SET @Page = 1;
    IF @PageSize < 1 SET @PageSize = 5;

    SET @Buscar = NULLIF(LTRIM(RTRIM(@Buscar)), '');
    SET @Estado = NULLIF(LTRIM(RTRIM(@Estado)), '');

    SELECT @TotalRegistros = COUNT(*)
    FROM dbo.Presupuestos P
    WHERE
        (@Buscar IS NULL OR
         CAST(P.PacienteId AS NVARCHAR(20)) LIKE '%' + @Buscar + '%'
         OR P.Observaciones LIKE '%' + @Buscar + '%')
        AND (@Estado IS NULL OR P.Estado = @Estado);

    SELECT
        P.Id,
        P.PacienteId,
        P.Fecha,
        P.Total,
        P.Estado,
        P.Observaciones
    FROM dbo.Presupuestos P
    WHERE
        (@Buscar IS NULL OR
         CAST(P.PacienteId AS NVARCHAR(20)) LIKE '%' + @Buscar + '%'
         OR P.Observaciones LIKE '%' + @Buscar + '%')
        AND (@Estado IS NULL OR P.Estado = @Estado)
    ORDER BY P.Fecha DESC, P.Id DESC
    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO

/* =====================================================
   2. OBTENER PRESUPUESTO POR ID
   ===================================================== */
CREATE PROCEDURE dbo.sp_obtener_presupuesto
(
    @Id INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        PacienteId,
        Fecha,
        Total,
        Estado,
        Observaciones
    FROM dbo.Presupuestos
    WHERE Id = @Id;
END;
GO

/* =====================================================
   3. REGISTRAR PRESUPUESTO
   ===================================================== */
CREATE PROCEDURE dbo.sp_registrar_presupuesto
(
    @PacienteId    INT,
    @Fecha         DATETIME2(7),
    @Total         DECIMAL(10,2),
    @Estado        NVARCHAR(MAX),
    @Observaciones NVARCHAR(MAX)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Presupuestos
    (
        PacienteId,
        Fecha,
        Total,
        Estado,
        Observaciones
    )
    VALUES
    (
        @PacienteId,
        @Fecha,
        @Total,
        @Estado,
        @Observaciones
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END;
GO

/* =====================================================
   4. ACTUALIZAR PRESUPUESTO
   ===================================================== */
CREATE PROCEDURE dbo.sp_actualizar_presupuesto
(
    @Id            INT,
    @PacienteId    INT,
    @Fecha         DATETIME2(7),
    @Total         DECIMAL(10,2),
    @Estado        NVARCHAR(MAX),
    @Observaciones NVARCHAR(MAX)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Presupuestos
    SET
        PacienteId = @PacienteId,
        Fecha = @Fecha,
        Total = @Total,
        Estado = @Estado,
        Observaciones = @Observaciones
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

/* =====================================================
   5. ELIMINAR PRESUPUESTO
   ===================================================== */
CREATE PROCEDURE dbo.sp_eliminar_presupuesto
(
    @Id INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Presupuestos
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO
