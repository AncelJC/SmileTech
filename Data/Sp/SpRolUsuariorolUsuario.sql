/*
CREATE PROCEDURE [dbo].[sp_listar_usuario_paginados]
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
        u.[Id],
        u.[NombreUsuario],
        u.[Nombres],
        u.[Apellidos],
        u.[Email],
        ISNULL(u.[Telefono], N'') AS [Telefono],
        u.[Activo],
        u.[FechaCreacion],
        u.[UltimoAcceso],
        ISNULL(
            (
                SELECT STRING_AGG(r.[Nombre], N', ')
                FROM [dbo].[UsuarioRoles] ur
                INNER JOIN [dbo].[Roles] r
                    ON ur.[RolId] = r.[Id]
                WHERE ur.[UsuarioId] = u.[Id]
            ),
            N'Sin rol'
        ) AS [Roles]
    FROM [dbo].[Usuarios] u
    ORDER BY u.[Id] ASC
    OFFSET @inicio ROWS
    FETCH NEXT @pageSize ROWS ONLY;

    SELECT COUNT(*) AS [TotalRegistros]
    FROM [dbo].[Usuarios];
END;
GO

CREATE PROCEDURE [dbo].[sp_agregar_usuario]
    @NombreUsuario NVARCHAR(50),
    @Nombres       NVARCHAR(100),
    @Apellidos     NVARCHAR(100),
    @Email         NVARCHAR(150),
    @PasswordHash  NVARCHAR(MAX),
    @Telefono      NVARCHAR(MAX),
    @Activo        BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM [dbo].[Usuarios]
        WHERE [NombreUsuario] = @NombreUsuario
    )
    BEGIN
        THROW 50001, 'El nombre de usuario ya está en uso.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM [dbo].[Usuarios]
        WHERE [Email] = @Email
    )
    BEGIN
        THROW 50002, 'El correo electrónico ya está registrado.', 1;
    END;

    INSERT INTO [dbo].[Usuarios]
    (
        [NombreUsuario],
        [Nombres],
        [Apellidos],
        [Email],
        [PasswordHash],
        [Telefono],
        [Activo],
        [FechaCreacion]
    )
    VALUES
    (
        @NombreUsuario,
        @Nombres,
        @Apellidos,
        @Email,
        @PasswordHash,
        @Telefono,
        @Activo,
        SYSDATETIME()
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [Id];
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_id_usuario]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.[Id],
        u.[NombreUsuario],
        u.[Nombres],
        u.[Apellidos],
        u.[Email],
        u.[PasswordHash],
        ISNULL(u.[Telefono], N'') AS [Telefono],
        u.[Activo],
        u.[FechaCreacion],
        u.[UltimoAcceso]
    FROM [dbo].[Usuarios] u
    WHERE u.[Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_usuario_por_username]
    @NombreUsuario NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.[Id],
        u.[NombreUsuario],
        u.[Nombres],
        u.[Apellidos],
        u.[Email],
        u.[PasswordHash],
        ISNULL(u.[Telefono], N'') AS [Telefono],
        u.[Activo],
        u.[FechaCreacion],
        u.[UltimoAcceso]
    FROM [dbo].[Usuarios] u
    WHERE u.[NombreUsuario] = @NombreUsuario;
END;
GO


CREATE PROCEDURE [dbo].[sp_editar_usuario]
    @Id            INT,
    @NombreUsuario NVARCHAR(50),
    @Nombres       NVARCHAR(100),
    @Apellidos     NVARCHAR(100),
    @Email         NVARCHAR(150),
    @Telefono      NVARCHAR(MAX),
    @Activo        BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM [dbo].[Usuarios]
        WHERE [Id] = @Id
    )
    BEGIN
        THROW 50003, 'El usuario no existe.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM [dbo].[Usuarios]
        WHERE [NombreUsuario] = @NombreUsuario
          AND [Id] <> @Id
    )
    BEGIN
        THROW 50001, 'El nombre de usuario ya está en uso por otro usuario.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM [dbo].[Usuarios]
        WHERE [Email] = @Email
          AND [Id] <> @Id
    )
    BEGIN
        THROW 50002, 'El correo electrónico ya está registrado por otro usuario.', 1;
    END;

    UPDATE [dbo].[Usuarios]
    SET
        [NombreUsuario] = @NombreUsuario,
        [Nombres]       = @Nombres,
        [Apellidos]     = @Apellidos,
        [Email]         = @Email,
        [Telefono]      = @Telefono,
        [Activo]        = @Activo
    WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_cambiar_password]
    @Id           INT,
    @PasswordHash NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM [dbo].[Usuarios]
        WHERE [Id] = @Id
    )
    BEGIN
        THROW 50003, 'El usuario no existe.', 1;
    END;

    UPDATE [dbo].[Usuarios]
    SET [PasswordHash] = @PasswordHash
    WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_actualizar_ultimo_acceso]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Usuarios]
    SET [UltimoAcceso] = SYSDATETIME()
    WHERE [Id] = @Id;

    IF @@ROWCOUNT = 0
    BEGIN
        THROW 50003, 'El usuario no existe.', 1;
    END;
END;
GO


CREATE PROCEDURE [dbo].[sp_eliminar_usuario]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM [dbo].[Usuarios]
        WHERE [Id] = @Id
    )
    BEGIN
        THROW 50003, 'El usuario no existe.', 1;
    END;

    DELETE FROM [dbo].[UsuarioRoles]
    WHERE [UsuarioId] = @Id;

    DELETE FROM [dbo].[Usuarios]
    WHERE [Id] = @Id;
END;
GO

CREATE PROCEDURE [dbo].[sp_listar_rol]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [Id],
        [Nombre],
        ISNULL([Descripcion], N'') AS [Descripcion],
        [Activo]
    FROM [dbo].[Roles]
    ORDER BY [Nombre] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_listar_rol_activos]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [Id],
        [Nombre],
        ISNULL([Descripcion], N'') AS [Descripcion]
    FROM [dbo].[Roles]
    WHERE [Activo] = 1
    ORDER BY [Nombre] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_roles_de_usuario]
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.[Id],
        r.[Nombre]
    FROM [dbo].[UsuarioRoles] ur
    INNER JOIN [dbo].[Roles] r
        ON ur.[RolId] = r.[Id]
    WHERE ur.[UsuarioId] = @UsuarioId
    ORDER BY r.[Nombre] ASC;
END;
GO


CREATE PROCEDURE [dbo].[sp_asignar_roles_usuario]
    @UsuarioId INT,
    @RolIds NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM [dbo].[Usuarios]
        WHERE [Id] = @UsuarioId
    )
    BEGIN
        THROW 50004, 'El usuario indicado no existe.', 1;
    END;

    DECLARE @Roles TABLE
    (
        RolId INT PRIMARY KEY
    );

    IF @RolIds IS NOT NULL
       AND LEN(LTRIM(RTRIM(@RolIds))) > 0
    BEGIN
        IF EXISTS (
            SELECT 1
            FROM STRING_SPLIT(@RolIds, ',')
            WHERE TRY_CAST(LTRIM(RTRIM(value)) AS INT) IS NULL
        )
        BEGIN
            THROW 50005, 'La lista de roles contiene identificadores inválidos.', 1;
        END;

        INSERT INTO @Roles (RolId)
        SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
        FROM STRING_SPLIT(@RolIds, ',');

        IF EXISTS (
            SELECT 1
            FROM @Roles rr
            LEFT JOIN [dbo].[Roles] r ON rr.RolId = r.Id
            WHERE r.Id IS NULL
        )
        BEGIN
            THROW 50006, 'Uno o más roles no existen.', 1;
        END;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM [dbo].[UsuarioRoles]
        WHERE [UsuarioId] = @UsuarioId;

        INSERT INTO [dbo].[UsuarioRoles]
        (
            [UsuarioId],
            [RolId]
        )
        SELECT
            @UsuarioId,
            RolId
        FROM @Roles;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO


IF NOT EXISTS (
    SELECT 1
    FROM [dbo].[Roles]
    WHERE [Nombre] = N'Admin'
)
BEGIN
    INSERT INTO [dbo].[Roles]
    ([Nombre], [Descripcion], [Activo])
    VALUES
    (N'Admin', N'Acceso total al sistema', 1);
END;

IF NOT EXISTS (
    SELECT 1
    FROM [dbo].[Roles]
    WHERE [Nombre] = N'Odontologo'
)
BEGIN
    INSERT INTO [dbo].[Roles]
    ([Nombre], [Descripcion], [Activo])
    VALUES
    (N'Odontologo', N'Profesional que atiende pacientes y tratamientos', 1);
END;

IF NOT EXISTS (
    SELECT 1
    FROM [dbo].[Roles]
    WHERE [Nombre] = N'Recepcionista'
)
BEGIN
    INSERT INTO [dbo].[Roles]
    ([Nombre], [Descripcion], [Activo])
    VALUES
    (N'Recepcionista', N'Gestión de citas, pacientes y cobros', 1);
END;
GO

*/