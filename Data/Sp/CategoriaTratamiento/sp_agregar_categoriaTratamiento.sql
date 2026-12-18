CREATE PROCEDURE sp_agregar_categoriaTratamiento
(
	@Nombre			NVARCHAR(100),
	@Descripcion	NVARCHAR(100),
	@Activo			BIT
)
AS
BEGIN
	INSERT INTO CategoriaTratamientos(
		Nombre,
		Descripcion,
		Activo
	)
	VALUES
	(
		@Nombre,
		@Descripcion,
		@Activo
	)
END