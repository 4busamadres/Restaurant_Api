namespace Restaurant_Api.Models
{
    public class Factura
    {
        public int IdFactura { get; set; }

        // Clave foránea
        public int IdReserva { get; set; }   // Relación con Reserva
        public decimal Total { get; set; }
        public DateTime FechaFactura { get; set; }

        // Navegación
        public Reserva Reserva { get; set; }  // Relación con Reserva
    }
}
