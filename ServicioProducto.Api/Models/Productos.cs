namespace ServicioProducto.Api.Models
{
    public class Productos
    {
        public int ID { get; set; }               // ID es identity
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }  
        public string? Categoria { get; set; }    
        public string? Imagen { get; set; }       
        public decimal Precio { get; set; }      
        public int Stock { get; set; }

    }
}
