namespace Restaurant_Api.Models
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }

        // Claves foráneas
        public int IdCliente { get; set; }       // Relación con Cliente
        public int IdMesa { get; set; }          // Relación con Mesa
        public int IdEmpleado { get; set; }      // Relación con Empleado

        // Navegación
        public Cliente Cliente { get; set; }     // Relación con Cliente
        public Mesa Mesa { get; set; }           // Relación con Mesa
        public Empleado Empleado { get; set; }   // Relación con Empleado
    }
}
