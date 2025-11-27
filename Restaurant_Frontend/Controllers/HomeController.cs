using Microsoft.AspNetCore.Mvc;
using Restaurant_Frontend.Models;
using System.Diagnostics;

namespace Restaurant_Fronted.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Clientes()
        {
            return View();
        }

        public IActionResult AgregarCliente()
        {
            return View();
        }

        public IActionResult EditarCliente(int id)
        {
            ViewBag.ClienteId = id;
            return View();
        }

        public IActionResult Reservas()
        {
            return View();
        }

        // --- AÑADE ESTE MÉTODO ---
        // Esto crea la página /Home/EditarReserva?id=5
        // [FromQuery] le dice a ASP.NET que busque el 'id' en la URL
        public IActionResult EditarReserva([FromQuery] int id)
        {
            // Pasamos el ID a la vista para que JavaScript pueda usarlo
            ViewBag.ReservaId = id;
            return View(); // Devuelve la vista "EditarReserva.cshtml"
        }
        // --- FIN DEL NUEVO MÉTODO ---
        public IActionResult AgregarReserva()
        {
            return View(); // Devuelve la vista "AgregarReserva.cshtml"
        }

        // --- GESTIÓN DE PEDIDOS (LO QUE TE FALTABA) ---
        public IActionResult Pedidos()
        {
            return View(); // Busca el archivo Views/Home/Pedidos.cshtml
        }

        public IActionResult AgregarPedido()
        {
            return View(); // Busca el archivo Views/Home/AgregarPedido.cshtml
        }

        public IActionResult EditarPedido()
        {
            return View(); // Busca el archivo Views/Home/AgregarPedido.cshtml
        }

        public IActionResult Facturas()
        {
            return View();
        }

        // En HomeController.cs

        public IActionResult Empleados()
        {
            return View();
        }

        public IActionResult AgregarEmpleado()
        {
            return View();
        }

        public IActionResult EditarEmpleado(int id)
        {
            ViewBag.EmpleadoId = id;
            return View();
        }

        // Agrega estas rutas en tu HomeController
        public IActionResult Mesas()
        {
            return View();
        }

        public IActionResult AgregarMesa()
        {
            return View();
        }

        public IActionResult EditarMesa(int id)
        {
            ViewBag.MesaId = id;
            return View();
        }

        // Agrega estas rutas
        public IActionResult Platos()
        {
            return View();
        }

        public IActionResult AgregarPlato()
        {
            return View();
        }

        public IActionResult EditarPlato(int id)
        {
            ViewBag.PlatoId = id;
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}