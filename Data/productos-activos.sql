SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() <> N'cafeteria'
    THROW 50001, 'Selecciona la base cafeteria antes de ejecutar este script.', 1;

IF COL_LENGTH(N'dbo.productos', N'activo') IS NULL
    ALTER TABLE dbo.productos ADD activo bit NOT NULL
        CONSTRAINT DF_productos_activo DEFAULT (1);

