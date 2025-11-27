using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_Api.Models; // Para Response y LoginRequest
using Microsoft.IdentityModel.Tokens; // Para JWT
using System.IdentityModel.Tokens.Jwt; // Para JWT
using System.Security.Claims; // Para JWT
using System.Text; // Para JWT
using System;
using System.Threading.Tasks;

namespace Restaurant_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly RestauranteDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(RestauranteDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            Response response = new Response();
            try
            {
                var empleado = await _context.Empleados.FirstOrDefaultAsync(
                    e => e.Email == request.Email && e.Password == request.Password
                );

                if (empleado == null)
                {
                    response.Message = "Email o contraseña incorrectos";
                    return NotFound(response);
                }

                string token = GenerateJwtToken(empleado);

                response.Success = true;
                response.Message = "Login exitoso";
                response.Data = new
                {
                    token = token,
                    empleado = empleado.Nombre,
                    rol = empleado.Puesto // Devolvemos el rol, es útil
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Error en el login: " + ex.Message;
                return BadRequest(response);
            }
        }

        private string GenerateJwtToken(Empleado empleado)
        {
            var jwtKey = _config["Jwt:Key"];
            var jwtIssuer = _config["Jwt:Issuer"];
            var jwtAudience = _config["Jwt:Audience"];

            if (string.IsNullOrEmpty(jwtKey))
            {
                throw new InvalidOperationException("Jwt:Key no está configurada en appsettings.json");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // --- ¡ESTA ES LA PARTE CRÍTICA! ---
            // Creamos los "Claims" (información) que irán dentro del token.
            var claims = new[]
            {
                // El ID del empleado. "Sub" es el estándar para "Subject" (Sujeto).
                new Claim(JwtRegisteredClaimNames.Sub, empleado.IdEmpleado.ToString()),
                
                // El Email
                new Claim(JwtRegisteredClaimNames.Email, empleado.Email),
                
                // El Puesto (para [Authorize(Roles = "Admin")])
                new Claim(ClaimTypes.Role, empleado.Puesto),
                
                // Un ID único para este token específico
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            // --- FIN DE LA PARTE CRÍTICA ---

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.Now.AddHours(8), // Duración del token
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    // Modelo simple para recibir los datos del login
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}