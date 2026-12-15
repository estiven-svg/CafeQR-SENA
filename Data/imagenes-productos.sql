SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'cafeteria'
    THROW 50001, 'Selecciona la base cafeteria antes de ejecutar este script.', 1;

BEGIN TRANSACTION;

IF COL_LENGTH('dbo.productos', 'imagen_ruta') IS NULL
    ALTER TABLE dbo.productos ADD imagen_ruta nvarchar(256) NULL;

CREATE TABLE #Fotos (id_producto int PRIMARY KEY, nombre nvarchar(100), archivo nvarchar(100));
INSERT #Fotos VALUES
    (1, N'Espresso', N'espresso.webp'),
    (2, N'Americano', N'americano.webp'),
    (3, N'Cappuccino', N'cappuccino.webp'),
    (4, N'Latte', N'latte.webp'),
    (5, N'Moka', N'moka.webp'),
    (6, N'Cold brew', N'cold-brew.webp'),
    (7, N'Frappé de café', N'frappe-de-cafe.webp'),
    (8, N'Limonada natural', N'limonada-natural.webp'),
    (9, N'Brownie de chocolate', N'brownie-de-chocolate.webp'),
    (10, N'Cheesecake de frutos rojos', N'cheesecake-de-frutos-rojos.webp'),
    (11, N'Croissant de mantequilla', N'croissant-de-mantequilla.webp'),
    (12, N'Arepa con queso', N'arepa-con-queso.webp'),
    (13, N'Tostada de aguacate', N'tostada-de-aguacate.webp'),
    (14, N'Sándwich de pollo', N'sandwich-de-pollo.webp'),
    (15, N'Galleta de avena', N'galleta-de-avena.webp');

IF EXISTS (
    SELECT 1 FROM #Fotos f
    LEFT JOIN dbo.productos p ON p.id_producto = f.id_producto AND p.nombre = f.nombre
    WHERE p.id_producto IS NULL
)
    THROW 50002, 'El catálogo cambió. Verifica los productos antes de asignar las fotos.', 1;

EXEC sys.sp_executesql N'
    UPDATE p SET imagen_ruta = N''/images/products/'' + f.archivo
    FROM dbo.productos p
    JOIN #Fotos f ON f.id_producto = p.id_producto
    WHERE p.imagen_ruta IS NULL OR p.imagen_ruta <> N''/images/products/'' + f.archivo;
';

COMMIT TRANSACTION;


