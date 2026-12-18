CREATE PROCEDURE sp_obtener_id_categoriaTratamiento
	@Id INT
AS
BEGIN
	SELECT
		Id,
		Nombre,
		Descripcion,
		Activo
	FROM CategoriaTratamientos
	WHERE Id = @Id;
END