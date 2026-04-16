-- Creación de la base de datos y la tabla
CREATE DATABASE SistemaInventario;
GO
USE SistemaInventario;
GO

CREATE TABLE Producto (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(18,2) NOT NULL,
    Cantidad INT NOT NULL,
    Descripcion NVARCHAR(255) NULL
);
GO

-- Procedimiento: Insertar Producto
CREATE PROCEDURE spInsertarProducto
    @Nombre NVARCHAR(100),
    @Precio DECIMAL(18,2),
    @Cantidad INT,
    @Descripcion NVARCHAR(255)
AS
BEGIN
    INSERT INTO Producto (Nombre, Precio, Cantidad, Descripcion)
    VALUES (@Nombre, @Precio, @Cantidad, @Descripcion);
END
GO

-- Procedimiento: Seleccionar Todos
CREATE PROCEDURE spSeleccionarTodosProductos
AS
BEGIN
    SELECT ID, Nombre, Precio, Cantidad, Descripcion FROM Producto;
END
GO

-- Procedimiento: Actualizar Producto
CREATE PROCEDURE spActualizarProducto
    @ID INT,
    @Nombre NVARCHAR(100),
    @Precio DECIMAL(18,2),
    @Cantidad INT,
    @Descripcion NVARCHAR(255)
AS
BEGIN
    UPDATE Producto
    SET Nombre = @Nombre, Precio = @Precio, Cantidad = @Cantidad, Descripcion = @Descripcion
    WHERE ID = @ID;
END
GO

-- Procedimiento: Eliminar Producto
CREATE PROCEDURE spEliminarProducto
    @ID INT
AS
BEGIN
    DELETE FROM Producto WHERE ID = @ID;
END
GO

