USE ProductosAppDB;
GO

-- =============================================
-- Procedimientos para Categorías
-- =============================================

-- Obtener todas las categorías activas
CREATE OR ALTER PROCEDURE sp_ObtenerCategorias
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Descripcion, Activo
    FROM Categorias
    WHERE Activo = 1
    ORDER BY Nombre;
END
GO

-- Obtener categoría por ID
CREATE OR ALTER PROCEDURE sp_ObtenerCategoriaPorId
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Descripcion, Activo
    FROM Categorias
    WHERE Id = @Id;
END
GO

-- Insertar nueva categoría
CREATE OR ALTER PROCEDURE sp_InsertarCategoria
    @Nombre nvarchar(50),
    @Descripcion nvarchar(200) = NULL,
    @Id int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO Categorias (Nombre, Descripcion, Activo)
        VALUES (@Nombre, @Descripcion, 1);

        SET @Id = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Actualizar categoría
CREATE OR ALTER PROCEDURE sp_ActualizarCategoria
    @Id int,
    @Nombre nvarchar(50),
    @Descripcion nvarchar(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        UPDATE Categorias
        SET Nombre = @Nombre,
            Descripcion = @Descripcion
        WHERE Id = @Id;

        IF @@ROWCOUNT = 0
            THROW 50001, 'Categoría no encontrada', 1;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Eliminar categoría (soft delete)
CREATE OR ALTER PROCEDURE sp_EliminarCategoria
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Verificar si hay productos asociados
        IF EXISTS (SELECT 1 FROM Productos WHERE CategoriaId = @Id AND Activo = 1)
        BEGIN
            THROW 50002, 'No se puede eliminar la categoría porque tiene productos asociados', 1;
        END

        UPDATE Categorias
        SET Activo = 0
        WHERE Id = @Id;

        IF @@ROWCOUNT = 0
            THROW 50001, 'Categoría no encontrada', 1;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- Procedimientos para Productos
-- =============================================

-- Obtener todos los productos activos con información de categoría
CREATE OR ALTER PROCEDURE sp_ObtenerProductos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock,
           p.CategoriaId, c.Nombre as CategoriaNombre,
           p.FechaCreacion, p.Activo
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id
    WHERE p.Activo = 1
    ORDER BY p.Nombre;
END
GO

-- Obtener producto por ID
CREATE OR ALTER PROCEDURE sp_ObtenerProductoPorId
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock,
           p.CategoriaId, c.Nombre as CategoriaNombre,
           p.FechaCreacion, p.Activo
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id
    WHERE p.Id = @Id;
END
GO

-- Obtener productos por categoría
CREATE OR ALTER PROCEDURE sp_ObtenerProductosPorCategoria
    @CategoriaId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock,
           p.CategoriaId, c.Nombre as CategoriaNombre,
           p.FechaCreacion, p.Activo
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id
    WHERE p.CategoriaId = @CategoriaId AND p.Activo = 1
    ORDER BY p.Nombre;
END
GO

-- Buscar productos por nombre
CREATE OR ALTER PROCEDURE sp_BuscarProductos
    @Termino nvarchar(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock,
           p.CategoriaId, c.Nombre as CategoriaNombre,
           p.FechaCreacion, p.Activo
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id
    WHERE (p.Nombre LIKE '%' + @Termino + '%'
           OR p.Descripcion LIKE '%' + @Termino + '%')
          AND p.Activo = 1
    ORDER BY p.Nombre;
END
GO

-- Insertar nuevo producto
CREATE OR ALTER PROCEDURE sp_InsertarProducto
    @Nombre nvarchar(100),
    @Descripcion nvarchar(500) = NULL,
    @Precio decimal(18,2),
    @Stock int,
    @CategoriaId int,
    @Id int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Verificar que la categoría existe y está activa
        IF NOT EXISTS (SELECT 1 FROM Categorias WHERE Id = @CategoriaId AND Activo = 1)
        BEGIN
            THROW 50003, 'La categoría especificada no existe o no está activa', 1;
        END

        INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, CategoriaId, FechaCreacion, Activo)
        VALUES (@Nombre, @Descripcion, @Precio, @Stock, @CategoriaId, GETDATE(), 1);

        SET @Id = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Actualizar producto
CREATE OR ALTER PROCEDURE sp_ActualizarProducto
    @Id int,
    @Nombre nvarchar(100),
    @Descripcion nvarchar(500) = NULL,
    @Precio decimal(18,2),
    @Stock int,
    @CategoriaId int
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Verificar que la categoría existe y está activa
        IF NOT EXISTS (SELECT 1 FROM Categorias WHERE Id = @CategoriaId AND Activo = 1)
        BEGIN
            THROW 50003, 'La categoría especificada no existe o no está activa', 1;
        END

        UPDATE Productos
        SET Nombre = @Nombre,
            Descripcion = @Descripcion,
            Precio = @Precio,
            Stock = @Stock,
            CategoriaId = @CategoriaId
        WHERE Id = @Id;

        IF @@ROWCOUNT = 0
            THROW 50004, 'Producto no encontrado', 1;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Eliminar producto (soft delete)
CREATE OR ALTER PROCEDURE sp_EliminarProducto
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        UPDATE Productos
        SET Activo = 0
        WHERE Id = @Id;

        IF @@ROWCOUNT = 0
            THROW 50004, 'Producto no encontrado', 1;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Actualizar stock de producto
CREATE OR ALTER PROCEDURE sp_ActualizarStockProducto
    @Id int,
    @NuevoStock int
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        UPDATE Productos
        SET Stock = @NuevoStock
        WHERE Id = @Id AND Activo = 1;

        IF @@ROWCOUNT = 0
            THROW 50004, 'Producto no encontrado o no está activo', 1;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Obtener productos con stock bajo
CREATE OR ALTER PROCEDURE sp_ObtenerProductosStockBajo
    @StockMinimo int = 5
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock,
           p.CategoriaId, c.Nombre as CategoriaNombre,
           p.FechaCreacion, p.Activo
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id
    WHERE p.Stock <= @StockMinimo AND p.Activo = 1
    ORDER BY p.Stock ASC, p.Nombre;
END
GO

PRINT 'Procedimientos almacenados creados correctamente';