<<<<<<< HEAD
# Netby - Backend 

Proyectos Microservicios en .NET 8:
- ServicioProducto.Api — CRUD de productos
- ServicioTransaccion.Api — CRUD de transacciones, gestión de transacciones (compra/venta), validación y ajuste de stock con ServicioProducto.Api

## Requisitos

- .NET SDK 8.x (instalado)
- Visual Studio 2022 (recomendado) con soporte .NET 8, con la version 2026 daba problemas.
- SQL Server (SQLEXPRESS o LocalDB) — accesible desde la máquina con nombre de servidor JORGEV\SQLEXPRESS.
- Crear base de datos con nombre: netby.
- Confiar en certificados de desarrollo (para HTTPS local): dotnet dev-certs https --trust.


## Contenido del repositorio

- ServicioProducto.Api/ — proyecto .NET de productos.
- ServicioTransaccion.Api/ — proyecto .NET de transacciones.
- Creacion_Tablas.sql — tablas
- README.md — este archivo
- .gitignore — (recomendado)

## Ejecucion del backend

- Ejecutar en Power shell dotnet dev-certs https --trust
- Abrir solucion en Visual Studio 2022.
- Configurar Varios proyectos de inicio: 
	Clic derecho en la solución / Establecer proyectos de inicio... / seleccionar Varios proyectos de inicio /
	marcar Iniciar en ServicioProducto.Api y en ServicioTransaccion.Api. seleccionar https, click Confirmar.
- Ejecutar.
- Se abre Swagger:
	ServicioProducto.Api: https://localhost:5001/swagger/index.html
	ServicioTransacciones.Api: https://localhost:5003/swagger/index.html
- Realizar prueba.
=======
# NetbyMicroservicio
>>>>>>> c1058c5bd412faea5a263cfca3251c73220cc068
