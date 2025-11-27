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
    public class ClientesController : ControllerBase
    {
        private readonly RestauranteDbContext _context;

        public ClientesController(RestauranteDbContext context)
        {
            _context = context;
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<IActionResult> GetClientes()
        {
            // REQUISITO: Usar clase Response
            Response response = new Response();
            try
            {
                var clientes = await _context.Clientes.ToListAsync();
                if (clientes.Count == 0)
                {
                    response.Message = "No hay clientes disponibles";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Clientes obtenidos con éxito";
                response.Data = clientes;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener clientes: " + ex.Message;
                return BadRequest(response);
            }
        }

        // GET: api/Clientes/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCliente(int id)
        {
            Response response = new Response();
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                {
                    response.Message = "Cliente no encontrado";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Cliente obtenido con éxito";
                response.Data = cliente;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener el cliente: " + ex.Message;
                return BadRequest(response);
            }
        }

        // POST: api/Clientes
        [HttpPost]
        public async Task<IActionResult> PostCliente(Cliente cliente)
        {
            Response response = new Response();
            try
            {
                // REQUISITO: Validación de no repetir (ej. por Email)
                var existe = await _context.Clientes.AnyAsync(c => c.Email == cliente.Email);
                if (existe)
                {
                    response.Message = "Ya existe un cliente con ese email";
                    return BadRequest(response);
                }

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Cliente creado con éxito";
                response.Data = cliente;

                return CreatedAtAction(nameof(GetCliente), new { id = cliente.IdCliente }, response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al crear el cliente: " + ex.Message;
                return BadRequest(response);
            }
        }

        // PUT: api/Clientes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCliente(int id, Cliente cliente)
        {
            Response response = new Response();
            if (id != cliente.IdCliente)
            {
                response.Message = "El ID no coincide";
                return BadRequest(response);
            }

            _context.Entry(cliente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Cliente actualizado correctamente";
                response.Data = cliente;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al actualizar el cliente: " + ex.Message;
                return BadRequest(response);
            }
        }

        // DELETE: api/Clientes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            Response response = new Response();
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                {
                    response.Message = "Cliente no encontrado";
                    return NotFound(response);
                }

                // REQUISITO: Validación de clave foránea
                var tieneReservas = await _context.Reservas.AnyAsync(r => r.IdCliente == id);
                if (tieneReservas)
                {
                    response.Message = "No se puede eliminar el cliente porque tiene reservas asociadas";
                    return BadRequest(response);
                }

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Cliente eliminado con éxito";
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al eliminar el cliente: " + ex.Message;
                return BadRequest(response);
            }
        }
    }
}