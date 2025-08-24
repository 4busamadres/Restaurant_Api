using Microsoft.EntityFrameworkCore;
using Restaurant_Api;

    var builder = WebApplication.CreateBuilder(args);

// Leer la cadena de conexión desde appsettings.json o User Secrets
var cs = builder.Configuration.GetConnectionString("DefaultConnection");

// Registrar el DbContext con SQL Server
builder.Services.AddDbContext<RestauranteDbContext>(opt =>
    opt.UseSqlServer(cs));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

