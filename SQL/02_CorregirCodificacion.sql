-- Corregir codificación UTF-8 en la base de datos
USE ProductosAppDB;
GO

-- Actualizar el producto con el nombre correcto
UPDATE Productos
SET Nombre = N'Pelota de fútbol'
WHERE Nombre LIKE '%Pelota de f%tbol%' OR Nombre LIKE '%Pelota de fÃºtbol%';

-- Verificar que se haya actualizado correctamente
SELECT Id, Nombre, Descripcion
FROM Productos
WHERE Nombre LIKE '%fútbol%' OR Nombre LIKE '%futbol%';

PRINT 'Codificación corregida para el producto de fútbol';