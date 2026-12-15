SET XACT_ABORT ON;

IF DB_NAME() <> N'cafeteria'
    THROW 50001, 'Selecciona la base cafeteria antes de ejecutar este script.', 1;

IF OBJECT_ID(N'dbo.favoritos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.favoritos (
        id_cliente int NOT NULL,
        id_producto int NOT NULL,
        CONSTRAINT PK_favoritos PRIMARY KEY (id_cliente, id_producto),
        CONSTRAINT FK_favoritos_clientes FOREIGN KEY (id_cliente)
            REFERENCES dbo.clientes(id_cliente),
        CONSTRAINT FK_favoritos_productos FOREIGN KEY (id_producto)
            REFERENCES dbo.productos(id_producto) ON DELETE CASCADE
    );
    CREATE INDEX IX_favoritos_producto ON dbo.favoritos(id_producto);
END;

