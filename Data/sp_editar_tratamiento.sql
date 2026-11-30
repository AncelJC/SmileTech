CREATE OR ALTER PROCEDURE sp_editar_tratamiento
	@Id					INT,
	@Nombre				VARCHAR(100),
	@Descripcion		VARCHAR(MAX),
	@Precio				DECIMAL(10,2),
	@DuracionMinutos	INT,
	@Activo				BIT,
	@CategoriaTratamientoId INT
AS
BEGIN
	UPDATE Tratamientos
	SET
		Nombre = @Nombre,
		Descripcion = @Descripcion,
		Precio = @Precio,
		DuracionMinutos = @DuracionMinutos,
		Activo = @Activo,
		CategoriaTratamientoId = @CategoriaTratamientoId
	WHERE Id = @Id
END