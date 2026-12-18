CREATE PROCEDURE sp_editar_categoriaTratamiento
	@Id				INT,
	@Nombre			VARCHAR(100),
	@Descripcion	VARCHAR(MAX),
	@Activo			BIT
AS
BEGIN
	UPDATE CategoriaTratamientos
	SET
		Nombre = @Nombre,
		Descripcion = @Descripcion,
		Activo = @Activo
	WHERE Id = @Id
END