using System.ComponentModel.DataAnnotations;

namespace Restaurant_Api.Models
{
    public class Factura
    {
        [Key] public int IdFactura { get; set; }
        public int IdReserva { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaFactura { get; set; }

        public Reserva? Reserva { get; set; }
    }
}
