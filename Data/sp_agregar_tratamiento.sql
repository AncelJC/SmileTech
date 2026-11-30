CREATE OR ALTER PROCEDURE sp_agregar_tratamiento
(
	@Nombre					NVARCHAR(150),
	@Descripcion			NVARCHAR(100),
	@Precio					DECIMAL(10,2),
	@DuracionMinutos		INT,
	@Activo					BIT,
	@CategoriaTratamientoId	INT
)
AS
BEGIN
	INSERT INTO Tratamientos(
		Nombre,
		Descripcion,
		Precio,
		DuracionMinutos,
		Activo,
		CategoriaTratamientoId
	)
	VALUES
	(
		@Nombre,
		@Descripcion,
		@Precio,
		@DuracionMinutos,
		@Activo,
		@CategoriaTratamientoId
	)
END