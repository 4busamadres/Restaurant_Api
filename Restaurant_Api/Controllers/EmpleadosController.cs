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
    public class EmpleadosController : ControllerBase
    {
        private readonly RestauranteDbContext _context;

        public EmpleadosController(RestauranteDbContext context)
        {
            _context = context;
        }

        // GET: api/Empleados
        [HttpGet]
        public async Task<IActionResult> GetEmpleados()
        {
            // REQUISITO: Usar clase Response
            Response response = new Response();
            try
            {
                var empleados = await _context.Empleados.ToListAsync();
                if (empleados.Count == 0)
                {
                    response.Message = "No hay empleados disponibles";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Empleados obtenidos con éxito";
                response.Data = empleados;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener empleados: " + ex.Message;
                return BadRequest(response);
            }
        }

        // GET: api/Empleados/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmpleado(int id)
        {
            Response response = new Response();
            try
            {
                var empleado = await _context.Empleados.FindAsync(id);
                if (empleado == null)
                {
                    response.Message = "Empleado no encontrado";
                    return NotFound(response);
                }

                response.Success = true;
                response.Message = "Empleado obtenido con éxito";
                response.Data = empleado;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al obtener el empleado: " + ex.Message;
                return BadRequest(response);
            }
        }

        // POST: api/Empleados
        [HttpPost]
        public async Task<IActionResult> PostEmpleado(Empleado empleado)
        {
            Response response = new Response();
            try
            {
                // REQUISITO: Validación de no repetir (por Email)
                var existe = await _context.Empleados.AnyAsync(e => e.Email == empleado.Email);
                if (existe)
                {
                    response.Message = "Ya existe un empleado con ese email";
                    return BadRequest(response);
                }

                // NOTA: En un proyecto real, encriptaríamos el password aquí
                // empleado.Password = Encriptar(empleado.Password);

                _context.Empleados.Add(empleado);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Empleado creado con éxito";
                response.Data = empleado;

                return CreatedAtAction(nameof(GetEmpleado), new { id = empleado.IdEmpleado }, response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al crear el empleado: " + ex.Message;
                return BadRequest(response);
            }
        }

        // PUT: api/Empleados/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpleado(int id, Empleado empleado)
        {
            Response response = new Response();
            if (id != empleado.IdEmpleado)
            {
                response.Message = "El ID no coincide";
                return BadRequest(response);
            }

            _context.Entry(empleado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Empleado actualizado correctamente";
                response.Data = empleado;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al actualizar el empleado: " + ex.Message;
                return BadRequest(response);
            }
        }

        // DELETE: api/Empleados/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            Response response = new Response();
            try
            {
                var empleado = await _context.Empleados.FindAsync(id);
                if (empleado == null)
                {
                    response.Message = "Empleado no encontrado";
                    return NotFound(response);
                }

                // REQUISITO: Validación de clave foránea
                // Esta validación SÍ es correcta, la dejamos
                var tieneReservas = await _context.Reservas.AnyAsync(r => r.IdEmpleado == id);
                if (tieneReservas)
                {
                    response.Message = "No se puede eliminar el empleado porque tiene reservas asociadas";
                    return BadRequest(response);
                }

                // (Aquí estaba el bloque de código incorrecto que borramos)

                _context.Empleados.Remove(empleado);
                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Empleado eliminado con éxito";
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error al eliminar el empleado: " + ex.Message;
                return BadRequest(response);
            }
        }
    }
}