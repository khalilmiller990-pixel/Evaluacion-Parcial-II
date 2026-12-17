using Evaluacion_Parcial_II.Data;
using Evaluacion_Parcial_II.Domain;
using Microsoft.EntityFrameworkCore;

namespace Evaluacion_Parcial_II.Services;

public sealed class StoreService(DbContextOptions<SalesDbContext> options)
{
    public void Initialize()
    {
        using var db = CreateContext();
        db.Database.EnsureCreated();
    }

    public List<Cliente> GetClientes() { using var db = CreateContext(); return db.Clientes.AsNoTracking().OrderBy(x => x.Nombre).ToList(); }
    public List<Producto> GetProductos() { using var db = CreateContext(); return db.Productos.AsNoTracking().OrderBy(x => x.Nombre).ToList(); }
    public List<Empleado> GetEmpleados() { using var db = CreateContext(); return db.Empleados.AsNoTracking().OrderBy(x => x.Nombre).ToList(); }
    public List<Venta> GetVentas() { using var db = CreateContext(); return db.Ventas.AsNoTracking().Include(x => x.Cliente).Include(x => x.Empleado).OrderByDescending(x => x.Fecha).ToList(); }
    public List<DetalleVenta> GetDetalles() { using var db = CreateContext(); return db.DetallesVenta.AsNoTracking().Include(x => x.Venta).ThenInclude(x => x!.Cliente).Include(x => x.Producto).OrderByDescending(x => x.VentaId).ToList(); }

    public void SaveCliente(Cliente entity)
    {
        Validate(entity);
        SaveEntity(entity);
    }
    public void SaveProducto(Producto entity)
    {
        Validate(entity);
        if (entity.Precio < 0 || entity.Existencia < 0) throw new InvalidOperationException("El precio y la existencia no pueden ser negativos.");
        SaveEntity(entity);
    }
    public void SaveEmpleado(Empleado entity)
    {
        Validate(entity);
        SaveEntity(entity);
    }

    public void DeleteCliente(int id) => DeleteEntity<Cliente>(id);
    public void DeleteProducto(int id) => DeleteEntity<Producto>(id);
    public void DeleteEmpleado(int id) => DeleteEntity<Empleado>(id);

    public void UpdateVenta(Venta venta)
    {
        using var db = CreateContext();
        var existing = db.Ventas.Find(venta.Id) ?? throw new InvalidOperationException("No se encontró la venta.");
        if (!db.Clientes.Any(x => x.Id == venta.ClienteId) || !db.Empleados.Any(x => x.Id == venta.EmpleadoId))
            throw new InvalidOperationException("Seleccione un cliente y un empleado existentes.");
        existing.Fecha = venta.Fecha;
        existing.ClienteId = venta.ClienteId;
        existing.EmpleadoId = venta.EmpleadoId;
        db.SaveChanges();
    }

    public void DeleteVenta(int id)
    {
        using var db = CreateContext();
        using var transaction = db.Database.BeginTransaction();
        var venta = db.Ventas.Include(x => x.Detalles).FirstOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("No se encontró la venta.");
        foreach (var detalle in venta.Detalles)
        {
            var producto = db.Productos.Find(detalle.ProductoId) ?? throw new InvalidOperationException("No se encontró un producto asociado a la venta.");
            producto.Existencia += detalle.Cantidad;
        }
        db.Ventas.Remove(venta);
        db.SaveChanges();
        transaction.Commit();
    }

    public void SaveDetalle(DetalleVenta detalle)
    {
        if (detalle.Cantidad <= 0 || detalle.PrecioUnitario < 0) throw new InvalidOperationException("La cantidad debe ser mayor que cero y el precio no puede ser negativo.");
        using var db = CreateContext();
        using var transaction = db.Database.BeginTransaction();
        if (!db.Ventas.Any(x => x.Id == detalle.VentaId)) throw new InvalidOperationException("Seleccione una venta existente.");
        var productoNuevo = db.Productos.Find(detalle.ProductoId) ?? throw new InvalidOperationException("Seleccione un producto existente.");
        var ventaAnteriorId = detalle.VentaId;
        if (detalle.Id == 0)
        {
            if (productoNuevo.Existencia < detalle.Cantidad) throw new InvalidOperationException("No hay existencia suficiente para este producto.");
            productoNuevo.Existencia -= detalle.Cantidad;
            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
            db.DetallesVenta.Add(detalle);
        }
        else
        {
            var existing = db.DetallesVenta.FirstOrDefault(x => x.Id == detalle.Id) ?? throw new InvalidOperationException("No se encontró el detalle.");
            var productoAnterior = db.Productos.Find(existing.ProductoId) ?? throw new InvalidOperationException("No se encontró el producto anterior.");
            productoAnterior.Existencia += existing.Cantidad;
            if (productoNuevo.Existencia < detalle.Cantidad) throw new InvalidOperationException("No hay existencia suficiente para este producto.");
            productoNuevo.Existencia -= detalle.Cantidad;
            existing.VentaId = detalle.VentaId;
            existing.ProductoId = detalle.ProductoId;
            existing.Cantidad = detalle.Cantidad;
            existing.PrecioUnitario = detalle.PrecioUnitario;
            existing.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
        }
        db.SaveChanges();
        UpdateSaleTotal(db, detalle.VentaId);
        if (ventaAnteriorId != detalle.VentaId) UpdateSaleTotal(db, ventaAnteriorId);
        db.SaveChanges();
        transaction.Commit();
    }

    public void DeleteDetalle(int id)
    {
        using var db = CreateContext();
        using var transaction = db.Database.BeginTransaction();
        var detalle = db.DetallesVenta.FirstOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("No se encontró el detalle.");
        var producto = db.Productos.Find(detalle.ProductoId) ?? throw new InvalidOperationException("No se encontró el producto asociado al detalle.");
        producto.Existencia += detalle.Cantidad;
        var ventaId = detalle.VentaId;
        db.DetallesVenta.Remove(detalle);
        db.SaveChanges();
        UpdateSaleTotal(db, ventaId);
        db.SaveChanges();
        transaction.Commit();
    }

    public void CreateSale(int clienteId, int empleadoId, int productoId, int cantidad, decimal precioUnitario, DateTime fecha)
    {
        if (cantidad <= 0 || precioUnitario < 0) throw new InvalidOperationException("La cantidad debe ser mayor que cero y el precio no puede ser negativo.");
        using var db = CreateContext();
        using var transaction = db.Database.BeginTransaction();
        if (!db.Clientes.Any(x => x.Id == clienteId) || !db.Empleados.Any(x => x.Id == empleadoId))
            throw new InvalidOperationException("Seleccione un cliente y un empleado existentes.");
        var producto = db.Productos.Find(productoId) ?? throw new InvalidOperationException("Seleccione un producto existente.");
        if (producto.Existencia < cantidad) throw new InvalidOperationException("No hay existencia suficiente para este producto.");
        producto.Existencia -= cantidad;
        var venta = new Venta { ClienteId = clienteId, EmpleadoId = empleadoId, Fecha = fecha, Total = cantidad * precioUnitario };
        venta.Detalles.Add(new DetalleVenta { ProductoId = productoId, Cantidad = cantidad, PrecioUnitario = precioUnitario, Subtotal = venta.Total });
        db.Ventas.Add(venta);
        db.SaveChanges();
        transaction.Commit();
    }

    public List<Venta> GetMonthlySales(int year, int month)
    {
        using var db = CreateContext();
        return db.Ventas.AsNoTracking().Include(x => x.Cliente).Include(x => x.Empleado)
            .Where(x => x.Fecha.Year == year && x.Fecha.Month == month).OrderBy(x => x.Fecha).ToList();
    }

    private SalesDbContext CreateContext() => new(options);

    private void SaveEntity<TEntity>(TEntity entity) where TEntity : class
    {
        using var db = CreateContext();
        if (GetId(entity) != 0) db.Update(entity);
        else db.Add(entity);
        db.SaveChanges();
    }

    private static int GetId(object entity) => entity switch
    {
        Cliente item => item.Id,
        Producto item => item.Id,
        Empleado item => item.Id,
        _ => throw new InvalidOperationException("Tipo de registro no compatible.")
    };

    private static void Validate(object entity) =>
        System.ComponentModel.DataAnnotations.Validator.ValidateObject(entity, new System.ComponentModel.DataAnnotations.ValidationContext(entity), validateAllProperties: true);

    private void DeleteEntity<TEntity>(int id) where TEntity : class
    {
        using var db = CreateContext();
        var entity = db.Set<TEntity>().Find(id) ?? throw new InvalidOperationException("No se encontró el registro.");
        db.Remove(entity);
        db.SaveChanges();
    }

    private static void UpdateSaleTotal(SalesDbContext db, int ventaId)
    {
        var venta = db.Ventas.Find(ventaId) ?? throw new InvalidOperationException("No se encontró la venta.");
        venta.Total = db.DetallesVenta.Where(x => x.VentaId == ventaId).Sum(x => (decimal?)x.Subtotal) ?? 0m;
    }
}
