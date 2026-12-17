using System.ComponentModel.DataAnnotations;

namespace Evaluacion_Parcial_II.Domain;

public sealed class Cliente
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(30)] public string Telefono { get; set; } = string.Empty;
    [MaxLength(120), EmailAddress] public string Email { get; set; } = string.Empty;
    [MaxLength(200)] public string Direccion { get; set; } = string.Empty;
}

public sealed class Producto
{
    public int Id { get; set; }
    [Required, MaxLength(40)] public string Codigo { get; set; } = string.Empty;
    [Required, MaxLength(120)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(80)] public string Categoria { get; set; } = string.Empty;
    [MaxLength(30)] public string Talla { get; set; } = string.Empty;
    [MaxLength(40)] public string Color { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Existencia { get; set; }
}

public sealed class Empleado
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(80)] public string Cargo { get; set; } = string.Empty;
    [MaxLength(30)] public string Telefono { get; set; } = string.Empty;
    [MaxLength(120), EmailAddress] public string Email { get; set; } = string.Empty;
}

public sealed class Venta
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public int EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }
    public decimal Total { get; set; }
    public List<DetalleVenta> Detalles { get; set; } = [];
}

public sealed class DetalleVenta
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public Venta? Venta { get; set; }
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
