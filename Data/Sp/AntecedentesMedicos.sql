-- =============================================================
-- STORED PROCEDURES: ANTECEDENTES MÉDICOS (SmileTech)
-- =============================================================

CREATE PROCEDURE [dbo].[sp_obtener_antecedente_por_paciente]
    @PacienteId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.[Id],
        a.[PacienteId],
        a.[Alergias],
        ISNULL(a.[DetalleAlergias], N'') AS [DetalleAlergias],
        a.[Diabetes],
        a.[Hipertension],
        a.[ProblemasCardiacos],
        a.[Embarazo],
        a.[Hemorragias],
        a.[Fuma],
        a.[ConsumeAlcohol],
        ISNULL(a.[MedicamentosActuales], N'') AS [MedicamentosActuales],
        ISNULL(a.[Observaciones], N'') AS [Observaciones],
        a.[FechaActualizacion]
    FROM [dbo].[AntecedenteMedicos] a
    WHERE a.[PacienteId] = @PacienteId;
END;
GO


CREATE PROCEDURE [dbo].[sp_obtener_id_antecedente]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.[Id],
        a.[PacienteId],
        a.[Alergias],
        ISNULL(a.[DetalleAlergias], N'') AS [DetalleAlergias],
        a.[Diabetes],
        a.[Hipertension],
        a.[ProblemasCardiacos],
        a.[Embarazo],
        a.[Hemorragias],
        a.[Fuma],
        a.[ConsumeAlcohol],
        ISNULL(a.[MedicamentosActuales], N'') AS [MedicamentosActuales],
        ISNULL(a.[Observaciones], N'') AS [Observaciones],
        a.[FechaActualizacion]
    FROM [dbo].[AntecedenteMedicos] a
    WHERE a.[Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_agregar_antecedente]
    @PacienteId           INT,
    @Alergias             BIT,
    @DetalleAlergias      NVARCHAR(MAX),
    @Diabetes             BIT,
    @Hipertension         BIT,
    @ProblemasCardiacos   BIT,
    @Embarazo             BIT,
    @Hemorragias          BIT,
    @Fuma                 BIT,
    @ConsumeAlcohol       BIT,
    @MedicamentosActuales NVARCHAR(MAX),
    @Observaciones        NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Pacientes] WHERE [Id] = @PacienteId)
        THROW 50001, N'El paciente indicado no existe.', 1;

    IF EXISTS (SELECT 1 FROM [dbo].[AntecedenteMedicos] WHERE [PacienteId] = @PacienteId)
        THROW 50002, N'El paciente ya tiene un antecedente médico registrado. Use editar.', 1;

    INSERT INTO [dbo].[AntecedenteMedicos]
    ([PacienteId], [Alergias], [DetalleAlergias], [Diabetes], [Hipertension],
     [ProblemasCardiacos], [Embarazo], [Hemorragias], [Fuma], [ConsumeAlcohol],
     [MedicamentosActuales], [Observaciones], [FechaActualizacion])
    VALUES
    (@PacienteId, @Alergias, @DetalleAlergias, @Diabetes, @Hipertension,
     @ProblemasCardiacos, @Embarazo, @Hemorragias, @Fuma, @ConsumeAlcohol,
     @MedicamentosActuales, @Observaciones, SYSDATETIME());

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [Id];
END;
GO


CREATE PROCEDURE [dbo].[sp_editar_antecedente]
    @Id                   INT,
    @Alergias             BIT,
    @DetalleAlergias      NVARCHAR(MAX),
    @Diabetes             BIT,
    @Hipertension         BIT,
    @ProblemasCardiacos   BIT,
    @Embarazo             BIT,
    @Hemorragias          BIT,
    @Fuma                 BIT,
    @ConsumeAlcohol       BIT,
    @MedicamentosActuales NVARCHAR(MAX),
    @Observaciones        NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[AntecedenteMedicos]
    SET [Alergias]             = @Alergias,
        [DetalleAlergias]      = @DetalleAlergias,
        [Diabetes]             = @Diabetes,
        [Hipertension]         = @Hipertension,
        [ProblemasCardiacos]   = @ProblemasCardiacos,
        [Embarazo]             = @Embarazo,
        [Hemorragias]          = @Hemorragias,
        [Fuma]                 = @Fuma,
        [ConsumeAlcohol]       = @ConsumeAlcohol,
        [MedicamentosActuales] = @MedicamentosActuales,
        [Observaciones]        = @Observaciones,
        [FechaActualizacion]   = SYSDATETIME()
    WHERE [Id] = @Id;
END;
GO


CREATE PROCEDURE [dbo].[sp_eliminar_antecedente]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[AntecedenteMedicos] WHERE [Id] = @Id;
END;
GO


-- Upsert: si el paciente no tiene antecedente, lo crea; si ya tiene, lo actualiza
CREATE PROCEDURE [dbo].[sp_guardar_antecedente_por_paciente]
    @PacienteId           INT,
    @Alergias             BIT,
    @DetalleAlergias      NVARCHAR(MAX),
    @Diabetes             BIT,
    @Hipertension         BIT,
    @ProblemasCardiacos   BIT,
    @Embarazo             BIT,
    @Hemorragias          BIT,
    @Fuma                 BIT,
    @ConsumeAlcohol       BIT,
    @MedicamentosActuales NVARCHAR(MAX),
    @Observaciones        NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Pacientes] WHERE [Id] = @PacienteId)
        THROW 50001, N'El paciente indicado no existe.', 1;

    DECLARE @IdExistente INT;
    SELECT @IdExistente = [Id] FROM [dbo].[AntecedenteMedicos] WHERE [PacienteId] = @PacienteId;

    IF @IdExistente IS NULL
    BEGIN
        INSERT INTO [dbo].[AntecedenteMedicos]
        ([PacienteId], [Alergias], [DetalleAlergias], [Diabetes], [Hipertension],
         [ProblemasCardiacos], [Embarazo], [Hemorragias], [Fuma], [ConsumeAlcohol],
         [MedicamentosActuales], [Observaciones], [FechaActualizacion])
        VALUES
        (@PacienteId, @Alergias, @DetalleAlergias, @Diabetes, @Hipertension,
         @ProblemasCardiacos, @Embarazo, @Hemorragias, @Fuma, @ConsumeAlcohol,
         @MedicamentosActuales, @Observaciones, SYSDATETIME());

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS [Id];
    END
    ELSE
    BEGIN
        UPDATE [dbo].[AntecedenteMedicos]
        SET [Alergias]             = @Alergias,
            [DetalleAlergias]      = @DetalleAlergias,
            [Diabetes]             = @Diabetes,
            [Hipertension]         = @Hipertension,
            [ProblemasCardiacos]   = @ProblemasCardiacos,
            [Embarazo]             = @Embarazo,
            [Hemorragias]          = @Hemorragias,
            [Fuma]                 = @Fuma,
            [ConsumeAlcohol]       = @ConsumeAlcohol,
            [MedicamentosActuales] = @MedicamentosActuales,
            [Observaciones]        = @Observaciones,
            [FechaActualizacion]   = SYSDATETIME()
        WHERE [Id] = @IdExistente;

        SELECT @IdExistente AS [Id];
    END;
END;
GO