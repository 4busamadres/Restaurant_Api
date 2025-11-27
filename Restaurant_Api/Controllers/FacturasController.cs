using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Api.Models;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Seguridad: Solo usuarios logueados
    public class FacturasController : ControllerBase
    {
        private readonly RestauranteDbContext _context;

        public FacturasController(RestauranteDbContext context)
        {
            _context = context;
        }

        // GET: api/Facturas (Para el historial)
        [HttpGet]
        public async Task<IActionResult> GetFacturas()
        {
            try
            {
                var facturas = await _context.Facturas
                    .Include(f => f.Reserva)
                        .ThenInclude(r => r.Cliente)
                    .OrderByDescending(f => f.FechaEmision)
                    .ToListAsync();

                // Usamos una respuesta estándar JSON
                return Ok(new { success = true, data = facturas });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // POST: api/Facturas (EL BOTÓN CERRAR MESA LLAMA AQUÍ)
        [HttpPost]
        public async Task<IActionResult> GenerarFactura(Factura facturaRequest)
        {
            try
            {
                // 1. Validar que la reserva exista
                var reserva = await _context.Reservas.FindAsync(facturaRequest.IdReserva);
                if (reserva == null)
                {
                    return BadRequest(new { success = false, message = "La reserva no existe." });
                }

                // 2. Validar si YA se cobró esta mesa (Evitar duplicados)
                bool yaExiste = await _context.Facturas.AnyAsync(f => f.IdReserva == facturaRequest.IdReserva);
                if (yaExiste)
                {
                    return BadRequest(new { success = false, message = "Esta mesa ya fue cerrada y facturada." });
                }

                // 3. CALCULAR EL TOTAL REAL (Suma de Pedidos)
                // Buscamos los pedidos de esa reserva y multiplicamos precio * cantidad
                var totalCalculado = await _context.Pedidos
                    .Where(p => p.IdReserva == facturaRequest.IdReserva)
                    .Include(p => p.Plato)
                    .SumAsync(p => p.Cantidad * p.Plato.Precio);

                if (totalCalculado <= 0)
                {
                    return BadRequest(new { success = false, message = "La mesa no tiene consumo ($0). Agregue pedidos antes de cerrar." });
                }

                // 4. Guardar la Factura
                Factura nuevaFactura = new Factura
                {
                    IdReserva = facturaRequest.IdReserva,
                    FechaEmision = DateTime.Now,
                    MetodoPago = facturaRequest.MetodoPago ?? "Efectivo",
                    Total = totalCalculado // Aquí asignamos el dinero real calculado
                };

                _context.Facturas.Add(nuevaFactura);
                await _context.SaveChangesAsync();

                // 5. (Opcional) Liberar la mesa automáticamente
                // var mesa = await _context.Mesas.FindAsync(reserva.IdMesa);
                // if(mesa != null) { mesa.Estado = "Disponible"; }
                // await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Mesa cerrada exitosamente.", data = nuevaFactura });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = "Error al facturar: " + ex.Message });
            }
        }

        // DELETE: Anular factura
        [HttpDelete("{id}")]
        public async Task<IActionResult> AnularFactura(int id)
        {
            var factura = await _context.Facturas.FindAsync(id);
            if (factura == null) return NotFound(new { success = false, message = "No encontrada" });

            _context.Facturas.Remove(factura);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Factura anulada" });
        }
    }
}