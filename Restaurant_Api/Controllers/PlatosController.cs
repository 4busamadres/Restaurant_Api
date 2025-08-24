using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Api.Models; // Asegúrate de que esté bien configurado el modelo y el DbContext

namespace Restaurant_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatosController : ControllerBase
    {
        private readonly RestauranteDbContext _context;

        // Constructor
        public PlatosController(RestauranteDbContext context)
        {
            _context = context;
        }

        // GET: api/platos (Obtiene todos los platos)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Plato>>> GetPlatos()
        {
            try
            {
                var platos = await _context.Platos
                    .Select(p => new
                    {
                        p.IdPlato,
                        p.Nombre,
                        p.Descripcion,
                        p.Precio,
                        p.Categoria
                    })
                    .ToListAsync();

                if (platos.Count == 0)
                {
                    return NotFound(new { message = "No hay platos disponibles" });
                }

                return Ok(platos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/platos/5 (Obtiene un plato específico por id)
        [HttpGet("{id}")]
        public async Task<ActionResult<Plato>> GetPlato(int id)
        {
            try
            {
                var plato = await _context.Platos.FindAsync(id);

                if (plato == null)
                {
                    return NotFound(new { message = "Plato no encontrado" });
                }

                return Ok(plato);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/platos (Agregar un nuevo plato)
        [HttpPost]
        public async Task<ActionResult<Plato>> PostPlato(Plato plato)
        {
            try
            {
                _context.Platos.Add(plato);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetPlato), new { id = plato.IdPlato }, plato);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/platos/5 (Actualizar un plato)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPlato(int id, Plato plato)
        {
            if (id != plato.IdPlato)
            {
                return BadRequest(new { message = "El ID no coincide" });
            }

            _context.Entry(plato).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Plato actualizado correctamente" });
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/platos/5 (Eliminar un plato)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlato(int id)
        {
            var plato = await _context.Platos.FindAsync(id);
            if (plato == null)
            {
                return NotFound(new { message = "Plato no encontrado" });
            }

            _context.Platos.Remove(plato);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
