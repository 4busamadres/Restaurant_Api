namespace Restaurant_Api.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }         // IdCliente en la base de datos
        public string Nombre { get; set; }         // Nombre del cliente
        public string Apellido { get; set; }       // Apellido del cliente
        public string Email { get; set; }          // Email del cliente
        public string Telefono { get; set; }       // Teléfono del cliente
        public string Direccion { get; set; }      // Dirección del cliente

    }
}
