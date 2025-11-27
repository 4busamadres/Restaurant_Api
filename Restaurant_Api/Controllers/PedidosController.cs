using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Api.Models;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;

namespace Restaurant_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly RestauranteDbContext _context;

        public PedidosController(RestauranteDbContext context)
        {
            _context = context;
        }

        // GET: api/Pedidos
        [HttpGet]
        public async Task<IActionResult> GetPedidos()
        {
            Response response = new Response();
            try
            {
                var pedidos = await _context.Pedidos
                                            .Include(p => p.Plato)     // Carga datos del plato
                                            .Include(p => p.Reserva)   // Carga datos de la reserva
                                                .ThenInclude(r => r.Cliente) // <--- CORRECCIÓN: Carga al Cliente dentro de la Reserva
                                            .ToListAsync();

                if (pedidos.Count == 0)
                {
                    response.Message = "No hay pedidos disponibles";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Pedidos obtenidos con éxito";
                response.Data = pedidos;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener pedidos: " + ex.Message;
                return BadRequest(response);
            }
        }

        // GET: api/Pedidos/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPedido(int id)
        {
            Response response = new Response();
            try
            {
                var pedido = await _context.Pedidos
                                           .Include(p => p.Plato)
                                           .Include(p => p.Reserva)
                                                .ThenInclude(r => r.Cliente) // <--- CORRECCIÓN TAMBIÉN AQUÍ
                                           .FirstOrDefaultAsync(p => p.IdPedido == id);

                if (pedido == null)
                {
                    response.Message = "Pedido no encontrado";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Pedido obtenido con éxito";
                response.Data = pedido;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener el pedido: " + ex.Message;
                return BadRequest(response);
            }
        }

        // POST: api/Pedidos
        [HttpPost]
        public async Task<IActionResult> PostPedido(Pedido pedido)
        {
            Response response = new Response();
            try
            {
                // Validar claves foráneas
                var reserva = await _context.Reservas.FindAsync(pedido.IdReserva);
                if (reserva == null)
                {
                    response.Message = "La reserva especificada no existe";
                    return BadRequest(response);
                }
                var plato = await _context.Platos.FindAsync(pedido.IdPlato);
                if (plato == null)
                {
                    response.Message = "El plato especificado no existe";
                    return BadRequest(response);
                }

                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Pedido creado con éxito";
                response.Data = pedido;

                return CreatedAtAction(nameof(GetPedido), new { id = pedido.IdPedido }, response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al crear el pedido: " + ex.Message;
                return BadRequest(response);
            }
        }

        // PUT: api/Pedidos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPedido(int id, Pedido pedido)
        {
            Response response = new Response();
            if (id != pedido.IdPedido)
            {
                response.Message = "El ID no coincide";
                return BadRequest(response);
            }

            _context.Entry(pedido).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Pedido actualizado correctamente";
                response.Data = pedido;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al actualizar el pedido: " + ex.Message;
                return BadRequest(response);
            }
        }

        // DELETE: api/Pedidos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePedido(int id)
        {
            Response response = new Response();
            try
            {
                var pedido = await _context.Pedidos.FindAsync(id);
                if (pedido == null)
                {
                    response.Message = "Pedido no encontrado";
                    return NotFound(response);
                }

                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Pedido eliminado con éxito";
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al eliminar el pedido: " + ex.Message;
                return BadRequest(response);
            }
        }
    }
}