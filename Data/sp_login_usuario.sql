ALTER PROCEDURE sp_login_usuario
    @NombreUsuario NVARCHAR(50),
    @PasswordHash NVARCHAR(MAX)
AS
BEGIN
    -- 1. Si el usuario existe y está activo, actualizamos su Último Acceso
    UPDATE Usuarios 
    SET UltimoAcceso = GETDATE()
    WHERE NombreUsuario = @NombreUsuario 
      AND PasswordHash = @PasswordHash 
      AND Activo = 1;

    -- 2. Devolvemos los datos del usuario y su rol para la sesión
    SELECT TOP 1 u.Id, u.NombreUsuario, u.Nombres, u.Apellidos, r.Nombre AS Rol
    FROM Usuarios u
    INNER JOIN UsuarioRoles ur ON u.Id = ur.UsuarioId
    INNER JOIN Roles r ON ur.RolId = r.Id
    WHERE u.NombreUsuario = @NombreUsuario 
      AND u.PasswordHash = @PasswordHash 
      AND u.Activo = 1;
END
GO