using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Api.Models;
using Microsoft.AspNetCore.Authorization; // REQUISITO: Para seguridad JWT
using System;
using System.Threading.Tasks;

namespace Restaurant_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // REQUISITO: Proteger todo el controlador
    public class PlatosController : ControllerBase
    {
        private readonly RestauranteDbContext _context;

        public PlatosController(RestauranteDbContext context)
        {
            _context = context;
        }

        // GET: api/Platos
        [HttpGet]
        public async Task<IActionResult> GetPlatos()
        {
            // REQUISITO: Usar clase Response
            Response response = new Response();
            try
            {
                var platos = await _context.Platos.ToListAsync();
                if (platos.Count == 0)
                {
                    response.Message = "No hay platos disponibles";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Platos obtenidos con éxito";
                response.Data = platos;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener platos: " + ex.Message;
                return BadRequest(response);
            }
        }

        // GET: api/Platos/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlato(int id)
        {
            Response response = new Response();
            try
            {
                var plato = await _context.Platos.FindAsync(id);
                if (plato == null)
                {
                    response.Message = "Plato no encontrado";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Plato obtenido con éxito";
                response.Data = plato;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener el plato: " + ex.Message;
                return BadRequest(response);
            }
        }

        // POST: api/Platos
        [HttpPost]
        public async Task<IActionResult> PostPlato(Plato plato)
        {
            Response response = new Response();
            try
            {
                // REQUISITO: Validación de no repetir (por Nombre)
                var existe = await _context.Platos.AnyAsync(p => p.Nombre == plato.Nombre);
                if (existe)
                {
                    response.Message = "Ya existe un plato con ese nombre";
                    return BadRequest(response);
                }

                _context.Platos.Add(plato);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Plato creado con éxito";
                response.Data = plato;

                return CreatedAtAction(nameof(GetPlato), new { id = plato.IdPlato }, response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al crear el plato: " + ex.Message;
                return BadRequest(response);
            }
        }

        // PUT: api/Platos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPlato(int id, Plato plato)
        {
            Response response = new Response();
            if (id != plato.IdPlato)
            {
                response.Message = "El ID no coincide";
                return BadRequest(response);
            }

            _context.Entry(plato).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Plato actualizado correctamente";
                response.Data = plato;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al actualizar el plato: " + ex.Message;
                return BadRequest(response);
            }
        }

        // DELETE: api/Platos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlato(int id)
        {
            Response response = new Response();
            try
            {
                var plato = await _context.Platos.FindAsync(id);
                if (plato == null)
                {
                    response.Message = "Plato no encontrado";
                    return NotFound(response);
                }

                // REQUISITO: Validación de clave foránea
                var tienePedidos = await _context.Pedidos.AnyAsync(p => p.IdPlato == id);
                if (tienePedidos)
                {
                    response.Message = "No se puede eliminar el plato porque tiene pedidos asociados";
                    return BadRequest(response);
                }

                _context.Platos.Remove(plato);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Plato eliminado con éxito";
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al eliminar el plato: " + ex.Message;
                return BadRequest(response);
            }
        }
    }
}