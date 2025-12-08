USE netby;

CREATE TABLE Productos (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Nombre  NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(500) NULL,
    Categoria   NVARCHAR(100) NULL,
    Imagen  VARCHAR(255) NULL,
    Precio  DECIMAL(10,2) NOT NULL,
    Stock   INT NOT NULL DEFAULT 0,
	FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
);

GO

CREATE TABLE Transacciones (
    ID      INT IDENTITY(1,1) PRIMARY KEY,
    Fecha   DATETIME NOT NULL DEFAULT GETDATE(),
    TipoTransaccion NVARCHAR(10) NOT NULL, -- / Palabra: compra o venta
    ProductoId INT NOT NULL,
    Cantidad   INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    PrecioTotal AS (Cantidad * PrecioUnitario) PERSISTED, 
    Detalle  NVARCHAR(500)  NULL,

    CONSTRAINT FK_Transacciones_Productos
      FOREIGN KEY (ProductoId) REFERENCES Productos(Id)
);


{
  "nombre": "Vitamina C",
  "descripcion": "Vitamina C Americana",
  "categoria": "medicamento",
  "imagen": "C:\\imagen\\medicamento\\vitc.jpg",
  "precio": 31,
  "stock": 8
}