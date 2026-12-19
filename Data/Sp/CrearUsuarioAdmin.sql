-- =============================================================
-- INSERTAR USUARIO ADMIN INICIAL
-- Reemplazá @Hash con el valor que generaste en el Paso 1
-- =============================================================

DECLARE @Hash NVARCHAR(MAX) = N'100000.uc1CvZLTutYT3f3ThQA8zA==.+YzJcTbN7kqYAfCzoYIFifKJfK3hgr/iRYaj5HKw2to=';

-- 1. Insertar el usuario admin (si no existe)
INSERT INTO [dbo].[Usuarios]
([NombreUsuario], [Nombres], [Apellidos], [Email], [PasswordHash], [Telefono], [Activo], [FechaCreacion])
SELECT N'admin', N'Administrador', N'Principal', N'admin@smiletech.com',
       @Hash, N'900000000', 1, SYSDATETIME()
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Usuarios] WHERE [NombreUsuario] = N'admin');

-- 2. Asignar rol Admin
DECLARE @AdminId INT = (SELECT [Id] FROM [dbo].[Usuarios] WHERE [NombreUsuario] = N'admin');
DECLARE @RolAdminId INT = (SELECT [Id] FROM [dbo].[Roles] WHERE [Nombre] = N'Admin');

INSERT INTO [dbo].[UsuarioRoles] ([UsuarioId], [RolId])
SELECT @AdminId, @RolAdminId
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[UsuarioRoles] WHERE [UsuarioId] = @AdminId AND [RolId] = @RolAdminId
);

-- 3. Verificar
SELECT u.Id, u.NombreUsuario, u.Nombres, u.Apellidos, u.Email, u.Activo, r.Nombre AS Rol
FROM [dbo].[Usuarios] u
INNER JOIN [dbo].[UsuarioRoles] ur ON ur.UsuarioId = u.Id
INNER JOIN [dbo].[Roles] r ON r.Id = ur.RolId
WHERE u.NombreUsuario = N'admin';

/*
 $password = "Admin123"
>> $salt = New-Object byte[] 16
>> [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($salt)
>> $pbkdf2 = New-Object System.Security.Cryptography.Rfc2898DeriveBytes($password, $salt, 100000, [System.Security.Cryptography.HashAlgorithmName]::SHA256)
>> $hash = $pbkdf2.GetBytes(32)
>> "100000.$([Convert]::ToBase64String($salt)).$([Convert]::ToBase64String($hash))"
100000.uc1CvZLTutYT3f3ThQA8zA==.+YzJcTbN7kqYAfCzoYIFifKJfK3hgr/iRYaj5HKw2to=
*/