using System.ComponentModel.DataAnnotations.Schema;

namespace ServicioTransaccion.Api.Models
{
    public class Transacciones
    {
        public int ID { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string TipoTransaccion { get; set; } = string.Empty; // "compra" o "venta"
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }


        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal PrecioTotal { get; set; } // calculado
        public string? Detalle { get; set; }

    }
}
