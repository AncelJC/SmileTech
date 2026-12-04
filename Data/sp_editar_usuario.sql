CREATE PROCEDURE sp_editar_usuario
    @Id INT,
    @NombreUsuario NVARCHAR(50),
    @Nombres NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @Email NVARCHAR(150),
    @PasswordHash NVARCHAR(MAX),
    @Telefono NVARCHAR(MAX),
    @Activo BIT,
    @RolId INT
AS
BEGIN
    UPDATE Usuarios
    SET NombreUsuario = @NombreUsuario,
        Nombres = @Nombres,
        Apellidos = @Apellidos,
        Email = @Email,
        PasswordHash = @PasswordHash,
        Telefono = ISNULL(@Telefono, ''),
        Activo = @Activo
    WHERE Id = @Id;

    DELETE FROM UsuarioRoles WHERE UsuarioId = @Id;
    INSERT INTO UsuarioRoles (UsuarioId, RolId) VALUES (@Id, @RolId);
END
GO
