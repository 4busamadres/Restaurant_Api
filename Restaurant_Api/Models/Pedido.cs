namespace Restaurant_Api.Models
{
    public class Pedido
    {
        public int IdPedido { get; set; }

        // Claves foráneas
        public int IdReserva { get; set; }   // Relación con Reserva
        public int IdPlato { get; set; }     // Relación con Plato

        public int Cantidad { get; set; }
        public DateTime FechaPedido { get; set; }

        // Navegación
        public Reserva Reserva { get; set; }  // Relación con Reserva
        public Plato Plato { get; set; }     // Relación con Plato
    }
}
