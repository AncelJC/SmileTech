CREATE PROCEDURE sp_listar_usuarios
AS
BEGIN
    SELECT u.*, r.Id AS RolId, r.Nombre AS RolNombre
    FROM Usuarios u
    LEFT JOIN UsuarioRoles ur ON u.Id = ur.UsuarioId
    LEFT JOIN Roles r ON ur.RolId = r.Id;
END
GO