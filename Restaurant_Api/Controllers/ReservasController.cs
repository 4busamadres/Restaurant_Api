using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Api.Models;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using System.Security.Claims; // Requerido para leer el Token
using System.IdentityModel.Tokens.Jwt; // Requerido para JwtRegisteredClaimNames

namespace Restaurant_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservasController : ControllerBase
    {
        private readonly RestauranteDbContext _context;

        public ReservasController(RestauranteDbContext context)
        {
            _context = context;
        }

        // GET: api/Reservas
        [HttpGet]
        public async Task<IActionResult> GetReservas()
        {
            Response response = new Response();
            try
            {
                var reservas = await _context.Reservas
                                        .Include(r => r.Cliente)
                                        .Include(r => r.Mesa)
                                        .Include(r => r.Empleado)
                                        .ToListAsync();
                if (reservas.Count == 0) { response.Message = "No hay reservas disponibles"; return NotFound(response); }
                response.Success = true; response.Message = "Reservas obtenidas con éxito"; response.Data = reservas;
                return Ok(response);
            }
            catch (Exception ex) { response.Message = "Error al obtener reservas: " + ex.Message; return BadRequest(response); }
        }

        // GET: api/Reservas/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReserva(int id)
        {
            Response response = new Response();
            try
            {
                var reserva = await _context.Reservas
                                        .Include(r => r.Cliente)
                                        .Include(r => r.Mesa)
                                        .Include(r => r.Empleado)
                                        .FirstOrDefaultAsync(r => r.IdReserva == id);
                if (reserva == null) { response.Message = "Reserva no encontrada"; return NotFound(response); }
                response.Success = true; response.Message = "Reserva obtenida con éxito"; response.Data = reserva;
                return Ok(response);
            }
            catch (Exception ex) { response.Message = "Error al obtener la reserva: " + ex.Message; return BadRequest(response); }
        }

        // POST: api/Reservas
        [HttpPost]
        public async Task<IActionResult> PostReserva(Reserva reserva)
        {
            Response response = new Response();
            try
            {
                var cliente = await _context.Clientes.FindAsync(reserva.IdCliente);
                if (cliente == null) { response.Message = "El cliente especificado no existe"; return BadRequest(response); }
                var mesa = await _context.Mesas.FindAsync(reserva.IdMesa);
                if (mesa == null) { response.Message = "La mesa especificada no existe"; return BadRequest(response); }

                var mesaOcupada = await _context.Reservas
                    .AnyAsync(r =>
                        r.IdMesa == reserva.IdMesa &&
                        r.Fecha == reserva.Fecha &&
                        r.Hora == reserva.Hora
                    );
                if (mesaOcupada) { response.Message = $"La mesa {reserva.IdMesa} ya está reservada para esa fecha y hora."; return BadRequest(response); }

                // --- ¡AQUÍ ESTÁ LA SOLUCIÓN A PRUEBA DE BALAS! ---
                // Intentamos leer el ID del token de DOS maneras:
                // 1. Como "Sub" (estándar JWT)
                // 2. Como "NameIdentifier" (estándar .NET)
                var empleadoIdString = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
                // --- FIN DE LA SOLUCIÓN ---

                if (string.IsNullOrEmpty(empleadoIdString))
                {
                    // Si AÚN ASÍ no lo encontramos, el token está malo (o es el viejo).
                    response.Message = "No se pudo identificar al empleado desde el token. Vuelva a iniciar sesión.";
                    return Unauthorized(response); // 401
                }

                reserva.IdEmpleado = int.Parse(empleadoIdString);

                _context.Reservas.Add(reserva);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Reserva creada con éxito";
                response.Data = reserva;

                return CreatedAtAction(nameof(GetReserva), new { id = reserva.IdReserva }, response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al crear la reserva: " + (ex.InnerException?.Message ?? ex.Message);
                return BadRequest(response);
            }
        }

        // PUT: api/Reservas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReserva(int id, [FromBody] Reserva reservaActualizada)
        {
            Response response = new Response();
            if (id != reservaActualizada.IdReserva) { response.Message = "El ID de la reserva no coincide."; return BadRequest(response); }
            try
            {
                var reservaEnDb = await _context.Reservas.FindAsync(id);
                if (reservaEnDb == null) { response.Message = "Reserva no encontrada."; return NotFound(response); }
                reservaEnDb.Fecha = reservaActualizada.Fecha;
                reservaEnDb.Hora = reservaActualizada.Hora;
                reservaEnDb.IdMesa = reservaActualizada.IdMesa;
                _context.Entry(reservaEnDb).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                response.Success = true; response.Message = "Reserva actualizada con éxito."; response.Data = reservaEnDb;
                return Ok(response);
            }
            catch (Exception ex) { response.Message = "Error al actualizar la reserva: " + ex.InnerException?.Message ?? ex.Message; return BadRequest(response); }
        }

        // DELETE: api/Reservas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReserva(int id)
        {
            Response response = new Response();
            try
            {
                var reserva = await _context.Reservas.FindAsync(id);
                if (reserva == null) { response.Message = "Reserva no encontrada"; return NotFound(response); }
                var tieneFacturas = await _context.Facturas.AnyAsync(f => f.IdReserva == id);
                if (tieneFacturas) { response.Message = "No se puede eliminar la reserva porque tiene facturas asociadas"; return BadRequest(response); }
                var tienePedidos = await _context.Pedidos.AnyAsync(p => p.IdReserva == id);
                if (tienePedidos) { response.Message = "No se puede eliminar la reserva porque tiene pedidos asociados"; return BadRequest(response); }
                _context.Reservas.Remove(reserva);
                await _context.SaveChangesAsync();
                response.Success = true; response.Message = "Reserva eliminada con éxito";
                return Ok(response);
            }
            catch (Exception ex) { response.Message = "Error al eliminar la reserva: " + ex.Message; return BadRequest(response); }
        }
    }
}