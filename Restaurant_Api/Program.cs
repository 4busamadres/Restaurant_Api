using Microsoft.EntityFrameworkCore;
using Restaurant_Api;
using Microsoft.AspNetCore.Authentication.JwtBearer; // IMPORTANTE: Para seguridad
using Microsoft.IdentityModel.Tokens;                 // IMPORTANTE: Para seguridad
using System.Text;                                     // IMPORTANTE: Para seguridad
using Microsoft.OpenApi.Models;                    // IMPORTANTE: Para Swagger

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration; // Variable para leer el appsettings

// 1. Configurar CORS (Permitir que tu frontend se conecte sin errores)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Leer la cadena de conexión
var cs = builder.Configuration.GetConnectionString("DefaultConnection");

// Registrar el DbContext (Mantenemos UseSqlServer como pediste)
// NOTA: Tu cadena de conexión tiene "Port=3306", lo cual es de MySQL.
// Si te da error de conexión aquí, es porque UseSqlServer no lee puertos de MySQL.
builder.Services.AddDbContext<RestauranteDbContext>(opt =>
    opt.UseSqlServer(cs));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 2. CONFIGURACIÓN JWT (Esto soluciona el Error 500)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = config["Jwt:Issuer"],
        ValidAudience = config["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]))
    };
});

// 3. CONFIGURACIÓN SWAGGER (Para que aparezca el botón del candado)
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Restaurant API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa tu token JWT aquí"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>() // CA1825 y CA1861: Usar Array.Empty<string>() en vez de new string[] {}
        }
    });
});

var app = builder.Build();

// Configurar Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 4. ACTIVAR CORS
app.UseCors("AllowAll");

// 5. EL ORDEN ES VITAL: Primero Autenticación, luego Autorización
app.UseAuthentication(); // <--- ESTO FALTABA
app.UseAuthorization();

app.MapControllers();

app.Run();