CREATE PROCEDURE sp_crear_usuario
    @NombreUsuario NVARCHAR(50),
    @Nombres NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @Email NVARCHAR(150),
    @PasswordHash NVARCHAR(MAX),
    @Telefono NVARCHAR(MAX),
    @RolId INT
AS
BEGIN
    INSERT INTO Usuarios (NombreUsuario, Nombres, Apellidos, Email, PasswordHash, Telefono, Activo, FechaCreacion)
    VALUES (@NombreUsuario, @Nombres, @Apellidos, @Email, @PasswordHash, ISNULL(@Telefono, ''), 1, GETDATE());

    DECLARE @NuevoId INT = SCOPE_IDENTITY();

    INSERT INTO UsuarioRoles (UsuarioId, RolId)
    VALUES (@NuevoId, @RolId);
END
GO