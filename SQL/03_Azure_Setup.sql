-- Script para configurar la base de datos en Azure SQL Database
-- Este script debe ejecutarse en Azure SQL Database

-- Crear tabla Categorias
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='Categorias')
BEGIN
    CREATE TABLE Categorias (
        Id int IDENTITY(1,1) PRIMARY KEY,
        Nombre nvarchar(50) NOT NULL,
        Descripcion nvarchar(200) NULL,
        Activo bit NOT NULL DEFAULT 1,
        CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre)
    );
END

-- Crear tabla Productos
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='Productos')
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

-- Crear índices
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Productos_CategoriaId')
BEGIN
    CREATE INDEX IX_Productos_CategoriaId ON Productos(CategoriaId);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Productos_Nombre')
BEGIN
    CREATE INDEX IX_Productos_Nombre ON Productos(Nombre);
END

-- Insertar datos iniciales en Categorias
IF NOT EXISTS (SELECT * FROM Categorias)
BEGIN
    INSERT INTO Categorias (Nombre, Descripcion, Activo) VALUES
    (N'Electrónicos', N'Productos electrónicos y tecnológicos', 1),
    (N'Ropa', N'Artículos de vestir y accesorios', 1),
    (N'Hogar', N'Artículos para el hogar y decoración', 1),
    (N'Deportes', N'Artículos deportivos y fitness', 1),
    (N'Libros', N'Libros y material educativo', 1);
END

-- Insertar datos iniciales en Productos
IF NOT EXISTS (SELECT * FROM Productos)
BEGIN
    INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, CategoriaId) VALUES
    (N'Laptop HP Pavilion', N'Laptop HP Core i5, 8GB RAM, 256GB SSD', 899.99, 10, 1),
    (N'Smartphone Samsung Galaxy', N'Samsung Galaxy S23, 128GB', 699.99, 15, 1),
    (N'iPhone 14', N'Apple iPhone 14, 128GB', 999.99, 8, 1),
    (N'Tablet iPad', N'Apple iPad 10.9 pulgadas', 449.99, 12, 1),
    (N'Camiseta Nike', N'Camiseta deportiva Nike Dri-FIT', 29.99, 50, 2),
    (N'Jeans Levis', N'Jeans Levis 501 Original', 79.99, 25, 2),
    (N'Zapatillas Adidas', N'Zapatillas Adidas Ultraboost', 129.99, 30, 2),
    (N'Sofá 3 plazas', N'Sofá cómodo de 3 plazas', 599.99, 5, 3),
    (N'Mesa de comedor', N'Mesa de comedor para 6 personas', 299.99, 8, 3),
    (N'Bicicleta montaña', N'Bicicleta de montaña 26 pulgadas', 399.99, 15, 4),
    (N'Pelota de fútbol', N'Pelota de fútbol oficial FIFA', 24.99, 100, 4),
    (N'El Quijote', N'Don Quijote de la Mancha - Cervantes', 19.99, 40, 5);
END

PRINT 'Base de datos configurada correctamente para Azure SQL Database';