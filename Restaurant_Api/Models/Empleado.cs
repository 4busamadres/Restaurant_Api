using System.ComponentModel.DataAnnotations;

namespace Restaurant_Api.Models
{
    public class Empleado
    {
        [Key] public int IdEmpleado { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Puesto { get; set; } = "";
        public decimal? Salario { get; set; }   // en BD es NULL
        public DateTime FechaIngreso { get; set; }

        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
