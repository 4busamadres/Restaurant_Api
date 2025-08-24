using System.ComponentModel.DataAnnotations;

namespace Restaurant_Api.Models
{
    public class Reserva
    {
        [Key] public int IdReserva { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int IdCliente { get; set; }
        public int IdMesa { get; set; }
        public int IdEmpleado { get; set; }

        public Cliente? Cliente { get; set; }
        public Mesa? Mesa { get; set; }
        public Empleado? Empleado { get; set; }
    }
}
