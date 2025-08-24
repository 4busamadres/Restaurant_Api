using System.ComponentModel.DataAnnotations;

namespace Restaurant_Api.Models
{
    public class Pedido
    {
        [Key] public int IdPedido { get; set; }
        public int IdReserva { get; set; }
        public int IdPlato { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaPedido { get; set; }

        public Reserva? Reserva { get; set; }
        public Plato? Plato { get; set; }
    }
}
