CREATE OR ALTER PROCEDURE sp_agregar_tratamiento
(
	@Nombre					NVARCHAR(150),
	@Descripcion			NVARCHAR(100),
	@CategoriaTratamientoId	INT,
	@Precio					DECIMAL(10,2),
	@DuracionMinutos		INT,
	@Activo					BIT
)
AS
BEGIN
	INSERT INTO Tratamientos(
		Nombre,
		Descripcion,
		CategoriaTratamientoId,
		Precio,
		DuracionMinutos,
		Activo
	)
	VALUES
	(
		@Nombre,
		@Descripcion,
		@CategoriaTratamientoId,
		@Precio,
		@DuracionMinutos,
		@Activo
	)
END