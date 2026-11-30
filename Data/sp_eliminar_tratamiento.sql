CREATE OR ALTER PROCEDURE sp_eliminar_tratamiento
	@Id INT
AS
BEGIN
	DELETE FROM Tratamientos
	WHERE Id = @Id
END