using Microsoft.EntityFrameworkCore;
using Restaurant_Api.Models;

namespace Restaurant_Api
{
    public class RestauranteDbContext : DbContext
    {
        public RestauranteDbContext(DbContextOptions<RestauranteDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Plato> Platos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Factura> Facturas { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.HasDefaultSchema("dbo");

            mb.Entity<Cliente>(e =>
            {
                e.ToTable("Clientes");
                e.HasKey(x => x.IdCliente);
                e.Property(x => x.IdCliente).HasColumnName("id_cliente");
                e.Property(x => x.Nombre).HasColumnName("nombre");
                e.Property(x => x.Apellido).HasColumnName("apellido");
                e.Property(x => x.Email).HasColumnName("email");
                e.Property(x => x.Telefono).HasColumnName("telefono");
                e.Property(x => x.Direccion).HasColumnName("direccion");
            });

            mb.Entity<Empleado>(e =>
            {
                e.ToTable("Empleados");
                e.HasKey(x => x.IdEmpleado);
                e.Property(x => x.IdEmpleado).HasColumnName("id_empleado");
                e.Property(x => x.Nombre).HasColumnName("nombre");
                e.Property(x => x.Apellido).HasColumnName("apellido");
                e.Property(x => x.Puesto).HasColumnName("puesto");
                e.Property(x => x.Salario).HasColumnName("salario").HasPrecision(10, 2);
                e.Property(x => x.FechaIngreso).HasColumnName("fecha_ingreso");
            });

            mb.Entity<Mesa>(e =>
            {
                e.ToTable("Mesas");
                e.HasKey(x => x.IdMesa);
                e.Property(x => x.IdMesa).HasColumnName("id_mesa");
                e.Property(x => x.Numero).HasColumnName("numero");
                e.Property(x => x.Capacidad).HasColumnName("capacidad");
                e.Property(x => x.Estado).HasColumnName("estado");
            });

            mb.Entity<Plato>(e =>
            {
                e.ToTable("Platos");
                e.HasKey(x => x.IdPlato);
                e.Property(x => x.IdPlato).HasColumnName("id_plato");
                e.Property(x => x.Nombre).HasColumnName("nombre");
                e.Property(x => x.Descripcion).HasColumnName("descripcion");
                e.Property(x => x.Precio).HasColumnName("precio").HasPrecision(10, 2);
                e.Property(x => x.Categoria).HasColumnName("categoria");
            });

            mb.Entity<Reserva>(e =>
            {
                e.ToTable("Reservas");
                e.HasKey(x => x.IdReserva);
                e.Property(x => x.IdReserva).HasColumnName("id_reserva");
                e.Property(x => x.Fecha).HasColumnName("fecha");
                e.Property(x => x.Hora).HasColumnName("hora");
                e.Property(x => x.IdCliente).HasColumnName("id_cliente");
                e.Property(x => x.IdMesa).HasColumnName("id_mesa");
                e.Property(x => x.IdEmpleado).HasColumnName("id_empleado");

                e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.IdCliente);
                e.HasOne(x => x.Mesa).WithMany().HasForeignKey(x => x.IdMesa);
                e.HasOne(x => x.Empleado).WithMany().HasForeignKey(x => x.IdEmpleado);
            });

            mb.Entity<Pedido>(e =>
            {
                e.ToTable("Pedidos");
                e.HasKey(x => x.IdPedido);
                e.Property(x => x.IdPedido).HasColumnName("id_pedido");
                e.Property(x => x.IdReserva).HasColumnName("id_reserva");
                e.Property(x => x.IdPlato).HasColumnName("id_plato");
                e.Property(x => x.Cantidad).HasColumnName("cantidad");
                e.Property(x => x.FechaPedido).HasColumnName("fecha_pedido");

                e.HasOne(x => x.Reserva).WithMany().HasForeignKey(x => x.IdReserva);
                e.HasOne(x => x.Plato).WithMany().HasForeignKey(x => x.IdPlato);
            });

            mb.Entity<Factura>(e =>
            {
                e.ToTable("Facturas");
                e.HasKey(x => x.IdFactura);
                e.Property(x => x.IdFactura).HasColumnName("id_factura");
                e.Property(x => x.IdReserva).HasColumnName("id_reserva");
                e.Property(x => x.Total).HasColumnName("total").HasPrecision(10, 2);
                e.Property(x => x.FechaFactura).HasColumnName("fecha_factura");

                e.HasOne(x => x.Reserva).WithMany().HasForeignKey(x => x.IdReserva);
            });
        }

    }
}
