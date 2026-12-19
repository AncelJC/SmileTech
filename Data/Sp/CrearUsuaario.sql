-- =============================================================
-- CARGA MASIVA DE USUARIOS
-- Todos entran con "Temporal123" y luego cambian su contraseña
-- =============================================================

DECLARE @Hash NVARCHAR(MAX) = N'PEGA_AQUI_EL_HASH_DE_Temporal123';

-- Insertar usuarios
INSERT INTO [dbo].[Usuarios]
([NombreUsuario], [Nombres], [Apellidos], [Email], [PasswordHash], [Telefono], [Activo], [FechaCreacion])
VALUES
(N'dr.perez',    N'Carlos', N'Pérez',   N'dr.perez@smiletech.com',    @Hash, N'911111111', 1, SYSDATETIME()),
(N'recepcion',   N'Ana',    N'López',   N'recepcion@smiletech.com',   @Hash, N'922222222', 1, SYSDATETIME()),
(N'dra.gomez',   N'Sofía',  N'Gómez',   N'dra.gomez@smiletech.com',   @Hash, N'944444444', 1, SYSDATETIME()),
(N'dr.ramirez',  N'Jorge',  N'Ramírez', N'dr.ramirez@smiletech.com',  @Hash, N'955555555', 1, SYSDATETIME()),
(N'recepcion2',  N'Laura',  N'Torres',  N'recepcion2@smiletech.com',  @Hash, N'966666666', 1, SYSDATETIME());

-- Asignar roles
DECLARE @RolAdmin INT = (SELECT [Id] FROM [dbo].[Roles] WHERE [Nombre] = N'Admin');
DECLARE @RolOdonto INT = (SELECT [Id] FROM [dbo].[Roles] WHERE [Nombre] = N'Odontologo');
DECLARE @RolRecep INT = (SELECT [Id] FROM [dbo].[Roles] WHERE [Nombre] = N'Recepcionista');

-- dr.perez → Odontologo
INSERT INTO [dbo].[UsuarioRoles] ([UsuarioId], [RolId])
SELECT u.Id, @RolOdonto FROM [dbo].[Usuarios] u WHERE u.NombreUsuario = N'dr.perez';

-- recepcion → Recepcionista
INSERT INTO [dbo].[UsuarioRoles] ([UsuarioId], [RolId])
SELECT u.Id, @RolRecep FROM [dbo].[Usuarios] u WHERE u.NombreUsuario = N'recepcion';

-- dra.gomez → Admin + Odontologo
INSERT INTO [dbo].[UsuarioRoles] ([UsuarioId], [RolId])
SELECT u.Id, @RolAdmin FROM [dbo].[Usuarios] u WHERE u.NombreUsuario = N'dra.gomez';
INSERT INTO [dbo].[UsuarioRoles] ([UsuarioId], [RolId])
SELECT u.Id, @RolOdonto FROM [dbo].[Usuarios] u WHERE u.NombreUsuario = N'dra.gomez';

-- dr.ramirez → Odontologo
INSERT INTO [dbo].[UsuarioRoles] ([UsuarioId], [RolId])
SELECT u.Id, @RolOdonto FROM [dbo].[Usuarios] u WHERE u.NombreUsuario = N'dr.ramirez';

-- recepcion2 → Recepcionista
INSERT INTO [dbo].[UsuarioRoles] ([UsuarioId], [RolId])
SELECT u.Id, @RolRecep FROM [dbo].[Usuarios] u WHERE u.NombreUsuario = N'recepcion2';

-- Verificar
SELECT u.Id, u.NombreUsuario, u.Nombres, u.Apellidos, u.Email,
       STRING_AGG(r.Nombre, N', ') AS Roles
FROM [dbo].[Usuarios] u
LEFT JOIN [dbo].[UsuarioRoles] ur ON ur.UsuarioId = u.Id
LEFT JOIN [dbo].[Roles] r ON r.Id = ur.RolId
GROUP BY u.Id, u.NombreUsuario, u.Nombres, u.Apellidos, u.Email
ORDER BY u.Id;

/*
PS C:\Users\Ancel Julcamoro\Music\Rep> $password = "Temporal123"
>> $salt = New-Object byte[] 16
>> [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($salt)
>> $pbkdf2 = New-Object System.Security.Cryptography.Rfc2898DeriveBytes($password, $salt, 100000, [System.Security.Cryptography.HashAlgorithmName]::SHA256)
>> $hash = $pbkdf2.GetBytes(32)
>> "100000.$([Convert]::ToBase64String($salt)).$([Convert]::ToBase64String($hash))"
100000./C1o84qRIc4OlLfui6iVyg==.IlZkbofVRZVC3BZt3mJznNtuhp8tQ018I+pB0A7hgwg=
*/