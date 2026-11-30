CREATE OR ALTER PROCEDURE sp_obtener_id_tratamiento
	@Id INT
AS
BEGIN
	SELECT
		Id,
		Nombre,
		Descripcion,
		Precio,
		DuracionMinutos,
		Activo,
		CategoriaTratamientoId
	FROM Tratamientos
	WHERE Id = @Id;
END