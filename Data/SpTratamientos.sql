
/* =====================================================
   1. LISTAR TRATAMIENTOS CON PAGINACIÓN Y BÚSQUEDA
   ===================================================== */
CREATE PROCEDURE dbo.sp_listar_tratamientos_paginados
(
    @Page           INT = 1,
    @PageSize       INT = 5,
    @Buscar         NVARCHAR(150) = NULL,
    @TotalRegistros INT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Page < 1 SET @Page = 1;
    IF @PageSize < 1 SET @PageSize = 5;

    SET @Buscar = NULLIF(LTRIM(RTRIM(@Buscar)), '');

    SELECT @TotalRegistros = COUNT(*)
    FROM dbo.Tratamientos T
    INNER JOIN dbo.CategoriaTratamientos C
        ON C.Id = T.CategoriaTratamientoId
    WHERE
        (@Buscar IS NULL
         OR T.Nombre LIKE '%' + @Buscar + '%'
         OR C.Nombre LIKE '%' + @Buscar + '%');

    SELECT
        T.Id,
        T.Nombre,
        T.Descripcion,
        T.CategoriaTratamientoId,
        C.Nombre AS NombreCategoria,
        T.Precio,
        T.DuracionMinutos,
        T.Activo
    FROM dbo.Tratamientos T
    INNER JOIN dbo.CategoriaTratamientos C
        ON C.Id = T.CategoriaTratamientoId
    WHERE
        (@Buscar IS NULL
         OR T.Nombre LIKE '%' + @Buscar + '%'
         OR C.Nombre LIKE '%' + @Buscar + '%')
    ORDER BY T.Id DESC
    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO

/* =====================================================
   2. OBTENER TRATAMIENTO POR ID
   ===================================================== */
CREATE PROCEDURE dbo.sp_obtener_tratamiento
(
    @Id INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        T.Id,
        T.Nombre,
        T.Descripcion,
        T.CategoriaTratamientoId,
        C.Nombre AS NombreCategoria,
        T.Precio,
        T.DuracionMinutos,
        T.Activo
    FROM dbo.Tratamientos T
    INNER JOIN dbo.CategoriaTratamientos C
        ON C.Id = T.CategoriaTratamientoId
    WHERE T.Id = @Id;
END;
GO

/* =====================================================
   3. REGISTRAR TRATAMIENTO
   ===================================================== */
CREATE PROCEDURE dbo.sp_registrar_tratamiento
(
    @Nombre                 NVARCHAR(150),
    @Descripcion            NVARCHAR(MAX),
    @CategoriaTratamientoId INT,
    @Precio                 DECIMAL(10,2),
    @DuracionMinutos        INT,
    @Activo                 BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Tratamientos
    (
        Nombre,
        Descripcion,
        CategoriaTratamientoId,
        Precio,
        DuracionMinutos,
        Activo
    )
    VALUES
    (
        @Nombre,
        @Descripcion,
        @CategoriaTratamientoId,
        @Precio,
        @DuracionMinutos,
        @Activo
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END;
GO

/* =====================================================
   4. ACTUALIZAR TRATAMIENTO
   ===================================================== */
CREATE PROCEDURE dbo.sp_actualizar_tratamiento
(
    @Id                     INT,
    @Nombre                 NVARCHAR(150),
    @Descripcion            NVARCHAR(MAX),
    @CategoriaTratamientoId INT,
    @Precio                 DECIMAL(10,2),
    @DuracionMinutos        INT,
    @Activo                 BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Tratamientos
    SET
        Nombre = @Nombre,
        Descripcion = @Descripcion,
        CategoriaTratamientoId = @CategoriaTratamientoId,
        Precio = @Precio,
        DuracionMinutos = @DuracionMinutos,
        Activo = @Activo
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

/* =====================================================
   5. DESACTIVAR TRATAMIENTO (ELIMINACIÓN LÓGICA)
   ===================================================== */
CREATE PROCEDURE dbo.sp_desactivar_tratamiento
(
    @Id INT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Tratamientos
    SET Activo = 0
    WHERE Id = @Id
      AND Activo = 1;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO
