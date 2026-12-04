CREATE PROCEDURE sp_eliminar_usuario
    @Id INT
AS
BEGIN
    DELETE FROM Usuarios WHERE Id = @Id;
END
GO