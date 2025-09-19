-- Crear base de datos
USE master;
GO

IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'ProductosAppDB')
BEGIN
    CREATE DATABASE ProductosAppDB;
END
GO

USE ProductosAppDB;
GO

-- Crear tabla Categorias
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categorias' AND xtype='U')
BEGIN
    CREATE TABLE Categorias (
        Id int IDENTITY(1,1) PRIMARY KEY,
        Nombre nvarchar(50) NOT NULL,
        Descripcion nvarchar(200) NULL,
        Activo bit NOT NULL DEFAULT 1,
        CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre)
    );
END
GO

-- Crear tabla Productos
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Productos' AND xtype='U')
BEGIN
    CREATE TABLE Productos (
        Id int IDENTITY(1,1) PRIMARY KEY,
        Nombre nvarchar(100) NOT NULL,
        Descripcion nvarchar(500) NULL,
        Precio decimal(18,2) NOT NULL,
        Stock int NOT NULL DEFAULT 0,
        CategoriaId int NOT NULL,
        FechaCreacion datetime2 NOT NULL DEFAULT GETDATE(),
        Activo bit NOT NULL DEFAULT 1,
        CONSTRAINT FK_Productos_Categorias FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id),
        CONSTRAINT CK_Productos_Precio CHECK (Precio > 0),
        CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0)
    );
END
GO

-- Crear índices
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Productos_CategoriaId')
BEGIN
    CREATE INDEX IX_Productos_CategoriaId ON Productos(CategoriaId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Productos_Nombre')
BEGIN
    CREATE INDEX IX_Productos_Nombre ON Productos(Nombre);
END
GO

-- Insertar datos iniciales en Categorias
IF NOT EXISTS (SELECT * FROM Categorias)
BEGIN
    INSERT INTO Categorias (Nombre, Descripcion, Activo) VALUES
    ('Electrónicos', 'Productos electrónicos y tecnológicos', 1),
    ('Ropa', 'Artículos de vestir y accesorios', 1),
    ('Hogar', 'Artículos para el hogar y decoración', 1),
    ('Deportes', 'Artículos deportivos y fitness', 1),
    ('Libros', 'Libros y material educativo', 1);
END
GO

-- Insertar datos iniciales en Productos
IF NOT EXISTS (SELECT * FROM Productos)
BEGIN
    INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, CategoriaId) VALUES
    ('Laptop HP Pavilion', 'Laptop HP Core i5, 8GB RAM, 256GB SSD', 899.99, 10, 1),
    ('Smartphone Samsung Galaxy', 'Samsung Galaxy S23, 128GB', 699.99, 15, 1),
    ('iPhone 14', 'Apple iPhone 14, 128GB', 999.99, 8, 1),
    ('Tablet iPad', 'Apple iPad 10.9 pulgadas', 449.99, 12, 1),
    ('Camiseta Nike', 'Camiseta deportiva Nike Dri-FIT', 29.99, 50, 2),
    ('Jeans Levis', 'Jeans Levis 501 Original', 79.99, 25, 2),
    ('Zapatillas Adidas', 'Zapatillas Adidas Ultraboost', 129.99, 30, 2),
    ('Sofá 3 plazas', 'Sofá cómodo de 3 plazas', 599.99, 5, 3),
    ('Mesa de comedor', 'Mesa de comedor para 6 personas', 299.99, 8, 3),
    ('Bicicleta montaña', 'Bicicleta de montaña 26 pulgadas', 399.99, 15, 4),
    ('Pelota de fútbol', 'Pelota de fútbol oficial FIFA', 24.99, 100, 4),
    ('El Quijote', 'Don Quijote de la Mancha - Cervantes', 19.99, 40, 5);
END
GO

PRINT 'Tablas creadas e inicializadas correctamente';