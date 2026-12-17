using Evaluacion_Parcial_II.Domain;
using Microsoft.EntityFrameworkCore;

namespace Evaluacion_Parcial_II.Data;

public sealed class SalesDbContext(DbContextOptions<SalesDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>().HasIndex(producto => producto.Codigo).IsUnique();
        modelBuilder.Entity<Producto>().Property(producto => producto.Precio).HasPrecision(12, 2);
        modelBuilder.Entity<Venta>().Property(venta => venta.Total).HasPrecision(12, 2);
        modelBuilder.Entity<DetalleVenta>().Property(detalle => detalle.PrecioUnitario).HasPrecision(12, 2);
        modelBuilder.Entity<DetalleVenta>().Property(detalle => detalle.Subtotal).HasPrecision(12, 2);
        modelBuilder.Entity<Venta>().HasOne(venta => venta.Cliente).WithMany().HasForeignKey(venta => venta.ClienteId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Venta>().HasOne(venta => venta.Empleado).WithMany().HasForeignKey(venta => venta.EmpleadoId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetalleVenta>().HasOne(detalle => detalle.Venta).WithMany(venta => venta.Detalles).HasForeignKey(detalle => detalle.VentaId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<DetalleVenta>().HasOne(detalle => detalle.Producto).WithMany().HasForeignKey(detalle => detalle.ProductoId).OnDelete(DeleteBehavior.Restrict);
    }
}
