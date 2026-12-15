:ON ERROR EXIT
-- Instalación inicial de CaféQR. Ejecutar con sqlcmd o con SSMS en modo SQLCMD.
USE master;
GO

IF DB_ID(N'cafeteria') IS NOT NULL
    THROW 50001, N'La base cafeteria ya existe. La instalación se canceló sin modificarla.', 1;

EXEC (N'CREATE DATABASE [cafeteria]');
GO

USE [cafeteria];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.categorias (
    id_categoria int IDENTITY(1,1) NOT NULL CONSTRAINT PK_categorias PRIMARY KEY,
    nombre varchar(50) NOT NULL CONSTRAINT UQ_categorias_nombre UNIQUE
);

CREATE TABLE dbo.clientes (
    id_cliente int IDENTITY(1,1) NOT NULL CONSTRAINT PK_clientes PRIMARY KEY,
    nombre varchar(100) NOT NULL,
    correo varchar(100) NOT NULL CONSTRAINT UQ_clientes_correo UNIQUE,
    telefono varchar(15) NULL,
    password_hash nvarchar(500) NULL
);

CREATE TABLE dbo.mesas (
    id_mesa int IDENTITY(1,1) NOT NULL CONSTRAINT PK_mesas PRIMARY KEY,
    numero int NOT NULL CONSTRAINT UQ_mesas_numero UNIQUE,
    capacidad int NOT NULL CONSTRAINT CK_mesas_capacidad CHECK (capacidad > 0),
    estado varchar(20) NOT NULL
        CONSTRAINT CK_mesas_estado CHECK (estado IN ('Disponible', 'Ocupada'))
);

CREATE TABLE dbo.productos (
    id_producto int IDENTITY(1,1) NOT NULL CONSTRAINT PK_productos PRIMARY KEY,
    nombre varchar(100) NOT NULL,
    precio decimal(10,2) NOT NULL CONSTRAINT CK_productos_precio CHECK (precio >= 0),
    id_categoria int NOT NULL CONSTRAINT FK_productos_categorias REFERENCES dbo.categorias(id_categoria),
    imagen_ruta nvarchar(256) NULL,
    activo bit NOT NULL CONSTRAINT DF_productos_activo DEFAULT (1)
);

CREATE TABLE dbo.pedidos (
    id_pedido int IDENTITY(1,1) NOT NULL CONSTRAINT PK_pedidos PRIMARY KEY,
    id_cliente int NOT NULL CONSTRAINT FK_pedidos_clientes REFERENCES dbo.clientes(id_cliente),
    id_mesa int NULL CONSTRAINT FK_pedidos_mesas REFERENCES dbo.mesas(id_mesa),
    fecha datetime NOT NULL CONSTRAINT DF_pedidos_fecha DEFAULT (GETDATE()),
    total decimal(10,2) NOT NULL CONSTRAINT CK_pedidos_total CHECK (total >= 0),
    estado varchar(20) NOT NULL
        CONSTRAINT CK_pedidos_estado CHECK (estado IN ('Pendiente', 'Preparando', 'Entregado', 'Cancelado'))
);

CREATE TABLE dbo.detalle_pedido (
    id_detalle int IDENTITY(1,1) NOT NULL CONSTRAINT PK_detalle_pedido PRIMARY KEY,
    id_pedido int NOT NULL CONSTRAINT FK_detalle_pedido_pedidos REFERENCES dbo.pedidos(id_pedido),
    id_producto int NOT NULL CONSTRAINT FK_detalle_pedido_productos REFERENCES dbo.productos(id_producto),
    cantidad int NOT NULL CONSTRAINT CK_detalle_pedido_cantidad CHECK (cantidad > 0),
    precio_unitario decimal(10,2) NOT NULL
        CONSTRAINT CK_detalle_pedido_precio CHECK (precio_unitario >= 0)
);

CREATE TABLE dbo.favoritos (
    id_cliente int NOT NULL,
    id_producto int NOT NULL,
    CONSTRAINT PK_favoritos PRIMARY KEY (id_cliente, id_producto),
    CONSTRAINT FK_favoritos_clientes FOREIGN KEY (id_cliente) REFERENCES dbo.clientes(id_cliente),
    CONSTRAINT FK_favoritos_productos FOREIGN KEY (id_producto)
        REFERENCES dbo.productos(id_producto) ON DELETE CASCADE
);

CREATE INDEX IX_favoritos_producto ON dbo.favoritos(id_producto);

SET IDENTITY_INSERT dbo.categorias ON;
INSERT dbo.categorias (id_categoria, nombre) VALUES
    (1, N'Café caliente'),
    (2, N'Bebidas frías'),
    (3, N'Repostería'),
    (4, N'Desayunos'),
    (5, N'Snacks');
SET IDENTITY_INSERT dbo.categorias OFF;

SET IDENTITY_INSERT dbo.productos ON;
INSERT dbo.productos (id_producto, nombre, precio, id_categoria, activo, imagen_ruta) VALUES
    (1, N'Espresso', 4500.00, 1, 1, N'/images/products/espresso.webp'),
    (2, N'Americano', 5000.00, 1, 1, N'/images/products/americano.webp'),
    (3, N'Cappuccino', 7000.00, 1, 1, N'/images/products/cappuccino.webp'),
    (4, N'Latte', 7500.00, 1, 1, N'/images/products/latte.webp'),
    (5, N'Moka', 8500.00, 1, 1, N'/images/products/moka.webp'),
    (6, N'Cold brew', 7000.00, 2, 1, N'/images/products/cold-brew.webp'),
    (7, N'Frappé de café', 9000.00, 2, 1, N'/images/products/frappe-de-cafe.webp'),
    (8, N'Limonada natural', 6000.00, 2, 1, N'/images/products/limonada-natural.webp'),
    (9, N'Brownie de chocolate', 5000.00, 3, 1, N'/images/products/brownie-de-chocolate.webp'),
    (10, N'Cheesecake de frutos rojos', 8000.00, 3, 1, N'/images/products/cheesecake-de-frutos-rojos.webp'),
    (11, N'Croissant de mantequilla', 5500.00, 3, 1, N'/images/products/croissant-de-mantequilla.webp'),
    (12, N'Arepa con queso', 6500.00, 4, 1, N'/images/products/arepa-con-queso.webp'),
    (13, N'Tostada de aguacate', 11000.00, 4, 1, N'/images/products/tostada-de-aguacate.webp'),
    (14, N'Sándwich de pollo', 12500.00, 5, 1, N'/images/products/sandwich-de-pollo.webp'),
    (15, N'Galleta de avena', 3500.00, 5, 1, N'/images/products/galleta-de-avena.webp');
SET IDENTITY_INSERT dbo.productos OFF;

SET IDENTITY_INSERT dbo.mesas ON;
INSERT dbo.mesas (id_mesa, numero, capacidad, estado) VALUES
    (1, 1, 2, 'Disponible'),
    (2, 2, 2, 'Disponible'),
    (3, 3, 2, 'Disponible'),
    (4, 4, 4, 'Disponible'),
    (5, 5, 4, 'Disponible'),
    (6, 6, 4, 'Disponible'),
    (7, 7, 4, 'Disponible'),
    (8, 8, 6, 'Disponible'),
    (9, 9, 6, 'Disponible'),
    (10, 10, 2, 'Disponible');
SET IDENTITY_INSERT dbo.mesas OFF;

COMMIT TRANSACTION;

SELECT DB_NAME() AS base,
    (SELECT COUNT(*) FROM dbo.categorias) AS categorias,
    (SELECT COUNT(*) FROM dbo.productos) AS productos,
    (SELECT COUNT(*) FROM dbo.mesas) AS mesas,
    (SELECT COUNT(*) FROM dbo.clientes) AS clientes,
    (SELECT COUNT(*) FROM dbo.pedidos) AS pedidos,
    (SELECT COUNT(*) FROM dbo.detalle_pedido) AS detalles,
    (SELECT COUNT(*) FROM dbo.favoritos) AS favoritos;
GO

