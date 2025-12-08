using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServicioProducto.Api.Data;
using ServicioProducto.Api.Models;
using ServicioProducto.Api.Helpers;

namespace ServicioProducto.Api.Controllers
{
		[ApiController]
		[Route("[controller]")]
		public class ProductosController : ControllerBase
		{
			private readonly ProductosDbContext _db;
			public ProductosController(ProductosDbContext DB)
			{
				_db = DB;
			}
				
			[HttpGet("hello")]
			public IActionResult Hello()
			{
				return Ok("hola");
			}
	
			[HttpGet]
			public async Task<IActionResult> GetAllProductos()
			{
				var productos = await _db.Productos
				.AsNoTracking()
				.Select(p => new ProductosListaDTO
                {
					ID = p.ID,
					Nombre = p.Nombre,
					Categoria = p.Categoria,
					Precio = p.Precio,
					Stock = p.Stock
				})
				.ToListAsync();
				return Respuestas.Success(productos);
			}

			
			[HttpPost]
			public async Task<IActionResult> Create([FromBody] ProductosCreaActDTO dto)
			{
				if (dto == null) return Respuestas.Error("Datos invalidos. La solicitud no puede estas vacia", 400);
			
				var prod = new Productos
                {
					Nombre = dto.Nombre,
					Descripcion = dto.Descripcion,
					Categoria = dto.Categoria,
					Imagen = dto.Imagen,
					Precio = dto.Precio,
					Stock = dto.Stock
				};

				_db.Productos.Add(prod);
				await _db.SaveChangesAsync();
				
			    return Respuestas.Created(
						data: prod,
						message: "Producto creado correctamente"
						);
        }

			
			// https://localhost:44328/Productos/1
			[HttpPut("{id:int}")]
			public async Task<IActionResult> Update(int id, [FromBody] ProductosCreaActDTO dto)
			{
				if (dto == null) return Respuestas.Error("Datos invalidos. La solicitud no puede estas vacia", 400);
				if (!ModelState.IsValid) return Respuestas.Error("Error de validación. Revise los datos enviados.", 400);

            var producto = await _db.Productos.FindAsync(id);
				if (producto == null) return Respuestas.Error("El producto no existe", 404);
				
				producto.Nombre = dto.Nombre;
				producto.Descripcion = dto.Descripcion;
				producto.Categoria = dto.Categoria;
				producto.Imagen = dto.Imagen;
				producto.Precio = dto.Precio;
				producto.Stock = dto.Stock;
				
				await _db.SaveChangesAsync();				
				return Respuestas.Success("Actualizado correctamente");
        }

			// https://localhost:44328/Productos/2
			[HttpDelete("{id:int}")]
			public async Task<IActionResult> Delete(int id)
			{
				var producto = await _db.Productos.FindAsync(id);
				if (producto == null) return Respuestas.Error("El producto no existe", 404);

				_db.Productos.Remove(producto);
				await _db.SaveChangesAsync();
				
				return Respuestas.Success("Eliminado correctamente");
        }

			[HttpPatch("{id:int}/stock")]
			public async Task<IActionResult> UpdateStock(int id, [FromBody] StockDTO dto)
			{
				if (dto == null)
					return Respuestas.Error("Datos invalidos. La solicitud no puede estas vacia", 400);

            var producto = await _db.Productos.FindAsync(id);
				if (producto == null)
					return Respuestas.Error($"No existe el producto {id}.", 404);

				var nuevoStock = producto.Stock + dto.Cambio;

				if (nuevoStock < 0)
					return Respuestas.Error("El stock no puede quedar en negativo.", 400); 

				producto.Stock = nuevoStock;
				await _db.SaveChangesAsync();

				return Respuestas.Success("Stock actualizado correctamente");
			}

        

        // https://localhost:44328/Productos/2
        [HttpGet("{id:int}")]
			public async Task<IActionResult> GetProducto(int id)
			{
				var pro = await _db.Productos.FindAsync(id);
				if (pro == null) return Respuestas.Error("Producto no encontrado", 404);
				return Respuestas.Success(pro);
			}
    }	
}
