namespace ServicioProducto.Api.Models
{
    public class ProductosListaDTO
    {
        public int ID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
