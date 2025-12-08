namespace ServicioTransaccion.Api.Models
{
    public class TransaccionesCreaActDTO
    {
        public string TipoTransaccion { get; set; } = string.Empty; // "compra" o "venta"
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string? Detalle { get; set; }
    }
}
