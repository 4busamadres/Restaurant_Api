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
    public class MesasController : ControllerBase
    {
        private readonly RestauranteDbContext _context;

        public MesasController(RestauranteDbContext context)
        {
            _context = context;
        }

        // GET: api/Mesas
        [HttpGet]
        public async Task<IActionResult> GetMesas()
        {
            Response response = new Response();
            try
            {
                // 1. Obtener todas las mesas
                var mesas = await _context.Mesas.OrderBy(m => m.Numero).ToListAsync();

                // 2. Obtener SOLO las reservas de HOY
                var hoy = DateTime.Today; // 00:00:00 de hoy
                var reservasHoy = await _context.Reservas
                                                .Where(r => r.Fecha.Date == hoy)
                                                .ToListAsync();

                // 3. Hora actual para comparar
                var ahora = DateTime.Now.TimeOfDay;

                // 4. Crear una lista temporal con el ESTADO CALCULADO
                var mesasCalculadas = mesas.Select(m =>
                {
                    // Buscamos si esta mesa tiene reserva hoy
                    // Ordenamos por hora para ver la más próxima
                    var reservaMesa = reservasHoy
                                        .Where(r => r.IdMesa == m.Numero) // Ojo: r.IdMesa debe coincidir con m.Numero o m.IdMesa según tu lógica
                                        .OrderBy(r => r.Hora)
                                        .FirstOrDefault();

                    string estadoCalculado = "Disponible"; // Por defecto

                    if (reservaMesa != null)
                    {
                        // Extraer la hora de la reserva (TimeSpan)
                        TimeSpan horaReserva = reservaMesa.Hora;

                        // LÓGICA DE ESTADOS:

                        // A. Si la reserva ya pasó hace más de 2 horas, asumimos que ya se fueron (Disponible)
                        // (Opcional: podrías chequear si hay pedido abierto, pero por ahora usemos tiempo)
                        if (ahora > horaReserva.Add(TimeSpan.FromHours(2)))
                        {
                            estadoCalculado = "Disponible";
                        }
                        // B. Si estamos en el rango de la reserva (desde 30 min antes hasta 2 horas después) -> OCUPADA
                        else if (ahora >= horaReserva.Subtract(TimeSpan.FromMinutes(30)) &&
                                 ahora <= horaReserva.Add(TimeSpan.FromHours(2)))
                        {
                            estadoCalculado = "Ocupada";
                        }
                        // C. Si la reserva es en el futuro hoy -> RESERVADA
                        else if (ahora < horaReserva)
                        {
                            estadoCalculado = "Reservada";
                        }
                    }

                    // Retornamos un objeto anónimo con la estructura que espera el Frontend
                    // PERO con el estado 'pisado' por nuestro cálculo
                    return new
                    {
                        m.IdMesa,
                        m.Numero,
                        m.Capacidad,
                        Estado = estadoCalculado // <--- AQUÍ ESTÁ LA MAGIA
                    };
                });

                response.Success = true;
                response.Data = mesasCalculadas;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error: " + ex.Message;
                return BadRequest(response);
            }
        }

        // GET: api/Mesas/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMesa(int id)
        {
            Response response = new Response();
            try
            {
                var mesa = await _context.Mesas.FindAsync(id);
                if (mesa == null)
                {
                    response.Message = "Mesa no encontrada";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Mesa obtenida con éxito";
                response.Data = mesa;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener la mesa: " + ex.Message;
                return BadRequest(response);
            }
        }

        // POST: api/Mesas
        [HttpPost]
        public async Task<IActionResult> PostMesa(Mesa mesa)
        {
            Response response = new Response();
            try
            {
                // REQUISITO: Validación de no repetir (por Número de Mesa)
                var existe = await _context.Mesas.AnyAsync(m => m.Numero == mesa.Numero);
                if (existe)
                {
                    response.Message = "Ya existe una mesa con ese número";
                    return BadRequest(response);
                }

                _context.Mesas.Add(mesa);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Mesa creada con éxito";
                response.Data = mesa;

                return CreatedAtAction(nameof(GetMesa), new { id = mesa.IdMesa }, response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al crear la mesa: " + ex.Message;
                return BadRequest(response);
            }
        }

        // PUT: api/Mesas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMesa(int id, Mesa mesa)
        {
            Response response = new Response();
            if (id != mesa.IdMesa)
            {
                response.Message = "El ID no coincide";
                return BadRequest(response);
            }

            _context.Entry(mesa).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Mesa actualizada correctamente";
                response.Data = mesa;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al actualizar la mesa: " + ex.Message;
                return BadRequest(response);
            }
        }

        // DELETE: api/Mesas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMesa(int id)
        {
            Response response = new Response();
            try
            {
                var mesa = await _context.Mesas.FindAsync(id);
                if (mesa == null)
                {
                    response.Message = "Mesa no encontrada";
                    return NotFound(response);
                }

                // REQUISITO: Validación de clave foránea
                var tieneReservas = await _context.Reservas.AnyAsync(r => r.IdMesa == id);
                if (tieneReservas)
                {
                    response.Message = "No se puede eliminar la mesa porque tiene reservas asociadas";
                    return BadRequest(response);
                }

                _context.Mesas.Remove(mesa);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Mesa eliminada con éxito";
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al eliminar la mesa: " + ex.Message;
                return BadRequest(response);
            }
        }
    }
}