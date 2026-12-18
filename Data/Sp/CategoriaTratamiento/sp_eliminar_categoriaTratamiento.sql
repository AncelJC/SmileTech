CREATE PROCEDURE sp_eliminar_categoriaTratamiento
	@Id INT
AS
BEGIN
	DELETE FROM CategoriaTratamientos
	WHERE Id = @Id
END