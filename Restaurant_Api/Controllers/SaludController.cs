using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Api;

namespace Restaurant_Api.Controllers
{
    [ApiController]
    [Route("api/salud")] 
    public class SaludController : ControllerBase
    {
        private readonly RestauranteDbContext _db;

        public SaludController(RestauranteDbContext db)
        {
            _db = db;
        }

        
        [HttpGet("db")]
        public async Task<IActionResult> Db()
        {
            
            var canConnect = await _db.Database.CanConnectAsync();
            return Ok(new { canConnect });
        }
    }
}
