using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Api;

namespace Restaurant_Api.Controllers
{
    [ApiController]
    [Route("api/salud")] // Esto puede ser '/api/health' también, dependiendo de tu preferencia
    public class SaludController : ControllerBase
    {
        private readonly RestauranteDbContext _db;

        public SaludController(RestauranteDbContext db)
        {
            _db = db;
        }

        // Este endpoint verifica la conexión a la base de datos
        [HttpGet("db")]
        public async Task<IActionResult> Db()
        {
            // Si la conexión a la base de datos es exitosa, retornará 'canConnect: true'
            var canConnect = await _db.Database.CanConnectAsync();
            return Ok(new { canConnect });
        }
    }
}
