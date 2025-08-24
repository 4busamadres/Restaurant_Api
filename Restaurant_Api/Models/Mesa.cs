using System.ComponentModel.DataAnnotations;

namespace Restaurant_Api.Models
{
    public class Mesa
    {
        [Key] public int IdMesa { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public string Estado { get; set; } = ""; // Disponible/Ocupada/Reservada
    }
}
