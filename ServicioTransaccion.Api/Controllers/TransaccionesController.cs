using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServicioTransaccion.Api.Data;
using ServicioTransaccion.Api.Models;
using System.Net.Http.Json;
using ServicioTransaccion.Api.Helpers;

namespace ServicioTransaccion.Api.Controllers
{
		[ApiController]
		[Route("[controller]")]
		public class TransaccionesController : ControllerBase
		{
			private readonly TransaccionesDbContext _db;
			private readonly IHttpClientFactory _httpFactory;
			public TransaccionesController(TransaccionesDbContext db, IHttpClientFactory httpFactory)
			{
				_db = db;
				_httpFactory = httpFactory;
				
			}

			
			[HttpGet("hello")]
			public IActionResult Hello()
			{
				return Ok("hola");
			}
	
			
			[HttpGet]
			public async Task<IActionResult> GetAllTransacciones([FromQuery] int? productoId, [FromQuery] string? tipo, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
			{
                var query = _db.Transacciones.AsNoTracking().AsQueryable();

                if (productoId.HasValue) query = query.Where(t => t.ProductoId == productoId.Value);
                if (!string.IsNullOrEmpty(tipo)) query = query.Where(t => t.TipoTransaccion == tipo);
                if (desde.HasValue) query = query.Where(t => t.Fecha >= desde.Value.Date);
                if (hasta.HasValue) query = query.Where(t => t.Fecha <= hasta.Value.Date.AddDays(1).AddTicks(-1));

                var list = await query
                    .OrderByDescending(t => t.Fecha)
                    .Select(t => new {
                        t.ID,
                        t.Fecha,
                        t.TipoTransaccion,
                        t.ProductoId,
                        t.Cantidad,
                        t.PrecioUnitario,
                        t.PrecioTotal,
                        t.Detalle
                    })
                    .ToListAsync();
                 return Respuestas.Success(list);
            }

       
        [HttpPost]
			public async Task<IActionResult> Create([FromBody] TransaccionesCreaActDTO dto)
			{
				if (dto == null) return Respuestas.Error("Datos invalidos. La solicitud no puede estas vacia", 400);

            if (dto.Cantidad <= 0) return Respuestas.Error("Cantidad debe ser mayor a 0.", 400); 
				if (dto.PrecioUnitario <= 0) return Respuestas.Error("Precio unitario debe ser mayor a 0.", 400);
				if (dto.TipoTransaccion != "venta" && dto.TipoTransaccion != "compra")
					return Respuestas.Error("TipoTransaccion debe ser 'venta' o 'compra'.", 400);
			
				var client = _httpFactory.CreateClient("ServicioProducto");
				var productResp = await client.GetAsync($"/Productos/{dto.ProductoId}");
				if (!productResp.IsSuccessStatusCode)
				{
					return Respuestas.Error("Producto no encontrado o error en ServicioProducto.Api.", 400);
				}

				
				var product = await productResp.Content.ReadFromJsonAsync<ProductoDto>();
				if (product == null) return Respuestas.Error("No se pudo leer respuesta de ServicioProducto.Api.", 400);

				
				if (dto.TipoTransaccion == "venta" && product.Stock < dto.Cantidad)
					return Respuestas.Error("Stock insuficiente.", 400);

                var cantcam = dto.TipoTransaccion == "venta" ? -dto.Cantidad : dto.Cantidad;
				var cargaPago = new { cambio = cantcam };
				var patchResp = await client.PatchAsJsonAsync($"/Productos/{dto.ProductoId}/stock", cargaPago);

				if (!patchResp.IsSuccessStatusCode)
				{
					return Respuestas.Error("Error al ajustar stock en ServicioProducto.", 500);
				}

				var trans = new Transacciones
				{
					Fecha = DateTime.UtcNow,
					TipoTransaccion = dto.TipoTransaccion,
					ProductoId = dto.ProductoId,
					Cantidad = dto.Cantidad,
					PrecioUnitario = dto.PrecioUnitario,					
					Detalle = dto.Detalle
				};

				_db.Transacciones.Add(trans);
				await _db.SaveChangesAsync();
                await _db.Entry(trans).ReloadAsync();
            
                return Respuestas.Created(
                    data: trans,
                    message: "Transaccion creada correctamente"
                    );
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TransaccionesCreaActDTO dto)
        {
            if (dto == null) return Respuestas.Error("Datos invalidos. La solicitud no puede estas vacia", 400);
            if (dto.Cantidad <= 0) return Respuestas.Error("Cantidad debe ser mayor que 0.", 400);
            if (dto.PrecioUnitario <= 0) return Respuestas.Error("PrecioUnitario debe ser mayor que 0.", 400);

            var trans = await _db.Transacciones.FindAsync(id);
            if (trans == null) return Respuestas.Error("Transaccion no encontrada", 404);

            var originalCantidad = trans.Cantidad;
            var cantcam = dto.Cantidad - originalCantidad; 

            if (cantcam != 0)
            {
               int ajuste;
                if (trans.TipoTransaccion == "venta")
                    ajuste = -cantcam; 
                else if (trans.TipoTransaccion == "compra")
                    ajuste = cantcam; 
                else
                    return Respuestas.Error("TipoTransaccion inválido en la transacción existente.", 400);
      
                var client = _httpFactory.CreateClient("ServicioProducto");
                var productResp = await client.GetAsync($"/Productos/{trans.ProductoId}");
                if (!productResp.IsSuccessStatusCode)
                    return Respuestas.Error("Producto no encontrado en ServicioProducto.", 400);

                var product = await productResp.Content.ReadFromJsonAsync<ProductoDto>();
                if (product == null) return Respuestas.Error("No se pudo obtener producto desde ServicioProducto.", 400);
     
                if (ajuste < 0 && product.Stock + ajuste < 0)
                    return Respuestas.Error("Stock insuficiente para realizar la transacción.", 400);

                var patchStock = new { cantcam = ajuste };
                
                var req = new HttpRequestMessage(new HttpMethod("PATCH"), $"/Productos/{trans.ProductoId}/stock")
                {
                    Content = JsonContent.Create(patchStock)
                };

                var respStock = await client.SendAsync(req);
                if (!respStock.IsSuccessStatusCode)
                {
                    return Respuestas.Error( "Error al ajustar stock en ServicioProducto.", 500);
                }
            }

            trans.Cantidad = dto.Cantidad;
            trans.PrecioUnitario = dto.PrecioUnitario;
            trans.PrecioTotal = dto.Cantidad * dto.PrecioUnitario; // se vuelve a calcular
            trans.Detalle = dto.Detalle;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return Respuestas.Error( "Error al actualizar la transacción.", 500);
            }

            return Respuestas.Success("Transaccion actualizada correctamente");
        }

         [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var trans = await _db.Transacciones.FindAsync(id);
            if (trans == null)
                return Respuestas.Error($"No existe la transacción con ID {id}.", 404);

            int ajuste;

            if (trans.TipoTransaccion == "venta")
            {
               ajuste = trans.Cantidad; // aumente
            }
            else if (trans.TipoTransaccion == "compra")
            {
               ajuste = -trans.Cantidad; // disminuye
            }
            else
            {
                return Respuestas.Error("TipoTransaccion inválido.", 400);
            }

            var client = _httpFactory.CreateClient("ServicioProducto");

           var productResp = await client.GetAsync($"/Productos/{trans.ProductoId}");
            if (!productResp.IsSuccessStatusCode)
                return Respuestas.Error("Producto no encontrado en ServicioProducto.", 400);

            var producto = await productResp.Content.ReadFromJsonAsync<ProductoDto>();
            if (producto == null)
                return Respuestas.Error("No se pudo obtener el producto desde ServicioProducto.", 400);

            if (ajuste < 0 && producto.Stock + ajuste < 0)
                return Respuestas.Error("No se puede eliminar la transacción: el stock quedaría negativo.", 400);

            var patchStock = new { cantcam = ajuste };
            var req = new HttpRequestMessage(new HttpMethod("PATCH"), $"/Productos/{trans.ProductoId}/stock")
            {
                Content = JsonContent.Create(patchStock)
            };

            var restStock = await client.SendAsync(req);

            if (!restStock.IsSuccessStatusCode)
            {               
                return Respuestas.Error("No se pudo ajustar stock en ServicioProducto.", 500);
            }

            _db.Transacciones.Remove(trans);
            await _db.SaveChangesAsync();

            return Respuestas.Success("Transaccion eliminada correctamente");
        }

         // https://localhost:5003/Productos/2
        [HttpGet("{id:int}")]
			public async Task<IActionResult> GetTransaccion(int id)
			{
				var tran = await _db.Transacciones.FindAsync(id);
				if (tran == null) return Respuestas.Error("Transaccion no encontrada",404);
				return Respuestas.Success(tran);
			}

        private class ProductoDto
        {
            public int ID { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public decimal Precio { get; set; }
            public int Stock { get; set; }
        }
    }	
}
