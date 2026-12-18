CREATE OR ALTER PROCEDURE sp_editar_tratamiento
	@Id						INT,
	@Nombre					VARCHAR(100),
	@Descripcion			VARCHAR(MAX),
	@CategoriaTratamientoId INT,
	@Precio					DECIMAL(10,2),
	@DuracionMinutos		INT,
	@Activo					BIT
AS
BEGIN
	UPDATE Tratamientos
	SET
		Nombre = @Nombre,
		Descripcion = @Descripcion,
		CategoriaTratamientoId = @CategoriaTratamientoId,
		Precio = @Precio,
		DuracionMinutos = @DuracionMinutos,
		Activo = @Activo
	WHERE Id = @Id
END