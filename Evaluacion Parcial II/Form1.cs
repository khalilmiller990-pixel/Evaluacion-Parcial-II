using Evaluacion_Parcial_II.Data;
using Evaluacion_Parcial_II.Domain;
using Evaluacion_Parcial_II.Forms;
using Evaluacion_Parcial_II.Services;
using Microsoft.EntityFrameworkCore;

namespace Evaluacion_Parcial_II
{
    public partial class Form1 : Form
    {
        private readonly StoreService service;
        private readonly DataGridView clientesGrid = CreateGrid();
        private readonly DataGridView productosGrid = CreateGrid();
        private readonly DataGridView empleadosGrid = CreateGrid();
        private readonly DataGridView ventasGrid = CreateGrid();
        private readonly DataGridView detallesGrid = CreateGrid();
        private readonly DataGridView reporteGrid = CreateGrid();
        private readonly DateTimePicker periodoReporte = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "MMMM yyyy", ShowUpDown = true, Width = 170 };
        private readonly Label resumenReporte = new() { AutoSize = true, Padding = new Padding(12, 8, 0, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        public Form1()
        {
            InitializeComponent();
            Text = "Sistema de ventas | Tienda de ropa";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 650);
            Size = new Size(1250, 780);
            Font = new Font("Segoe UI", 9F);

            var databaseFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TiendaRopaVentas");
            Directory.CreateDirectory(databaseFolder);
            var options = new DbContextOptionsBuilder<SalesDbContext>()
                .UseSqlite($"Data Source={Path.Combine(databaseFolder, "ventas.db")}")
                .Options;
            service = new StoreService(options);
            service.Initialize();
            BuildInterface();
            RefreshData();
        }

        private void BuildInterface()
        {
            var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 6) };
            tabs.TabPages.Add(CreateManagementTab("Clientes", clientesGrid,
                ["ID", "Nombre", "Teléfono", "Correo", "Dirección"],
                CreateCliente, EditCliente, DeleteCliente));
            tabs.TabPages.Add(CreateManagementTab("Productos", productosGrid,
                ["ID", "Código", "Nombre", "Categoría", "Talla", "Color", "Precio", "Existencia"],
                CreateProducto, EditProducto, DeleteProducto));
            tabs.TabPages.Add(CreateManagementTab("Empleados", empleadosGrid,
                ["ID", "Nombre", "Cargo", "Teléfono", "Correo"],
                CreateEmpleado, EditEmpleado, DeleteEmpleado));
            tabs.TabPages.Add(CreateManagementTab("Ventas", ventasGrid,
                ["ID", "Fecha", "Cliente", "Empleado", "Total"],
                CreateVenta, EditVenta, DeleteVenta));
            tabs.TabPages.Add(CreateManagementTab("Detalles de venta", detallesGrid,
                ["ID", "Venta", "Cliente", "Producto", "Cantidad", "Precio unitario", "Subtotal"],
                CreateDetalle, EditDetalle, DeleteDetalle));
            tabs.TabPages.Add(CreateReportTab());
            Controls.Add(tabs);
        }

        private TabPage CreateManagementTab(string title, DataGridView grid, string[] headers, Action create, Action edit, Action delete)
        {
            var page = new TabPage(title) { Padding = new Padding(12) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 0, 0, 10) };
            toolbar.Controls.Add(CreateButton("Nuevo", create));
            toolbar.Controls.Add(CreateButton("Editar seleccionado", edit));
            toolbar.Controls.Add(CreateButton("Eliminar seleccionado", delete));
            toolbar.Controls.Add(CreateButton("Actualizar", RefreshData));
            ConfigureGrid(grid, headers);
            layout.Controls.Add(toolbar, 0, 0);
            layout.Controls.Add(grid, 0, 1);
            page.Controls.Add(layout);
            return page;
        }

        private TabPage CreateReportTab()
        {
            var page = new TabPage("Reporte mensual") { Padding = new Padding(12) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 0, 0, 8) };
            toolbar.Controls.Add(new Label { Text = "Mes del reporte:", AutoSize = true, Padding = new Padding(0, 8, 4, 0) });
            toolbar.Controls.Add(periodoReporte);
            toolbar.Controls.Add(CreateButton("Generar reporte", GenerateReport));
            ConfigureGrid(reporteGrid, ["ID venta", "Fecha", "Cliente", "Empleado", "Total"]);
            layout.Controls.Add(toolbar, 0, 0);
            layout.Controls.Add(resumenReporte, 0, 1);
            layout.Controls.Add(reporteGrid, 0, 2);
            page.Controls.Add(layout);
            return page;
        }

        private static Button CreateButton(string text, Action action)
        {
            var button = new Button { Text = text, AutoSize = true, Padding = new Padding(8, 4, 8, 4), Margin = new Padding(0, 0, 8, 0) };
            button.Click += (_, _) => action();
            return button;
        }

        private static DataGridView CreateGrid() => new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.Fixed3D
        };

        private static void ConfigureGrid(DataGridView grid, string[] headers)
        {
            grid.Columns.Clear();
            foreach (var header in headers) grid.Columns.Add(header, header);
        }

        private static void AddRow(DataGridView grid, object item, params object?[] values)
        {
            var index = grid.Rows.Add(values);
            grid.Rows[index].Tag = item;
        }

        private static T Selected<T>(DataGridView grid) where T : class =>
            grid.CurrentRow?.Tag as T ?? throw new InvalidOperationException("Seleccione un registro de la tabla.");

        private void RefreshData()
        {
            clientesGrid.Rows.Clear();
            foreach (var item in service.GetClientes()) AddRow(clientesGrid, item, item.Id, item.Nombre, item.Telefono, item.Email, item.Direccion);
            productosGrid.Rows.Clear();
            foreach (var item in service.GetProductos()) AddRow(productosGrid, item, item.Id, item.Codigo, item.Nombre, item.Categoria, item.Talla, item.Color, item.Precio.ToString("C2"), item.Existencia);
            empleadosGrid.Rows.Clear();
            foreach (var item in service.GetEmpleados()) AddRow(empleadosGrid, item, item.Id, item.Nombre, item.Cargo, item.Telefono, item.Email);
            ventasGrid.Rows.Clear();
            foreach (var item in service.GetVentas()) AddRow(ventasGrid, item, item.Id, item.Fecha.ToString("dd/MM/yyyy HH:mm"), item.Cliente?.Nombre, item.Empleado?.Nombre, item.Total.ToString("C2"));
            detallesGrid.Rows.Clear();
            foreach (var item in service.GetDetalles()) AddRow(detallesGrid, item, item.Id, item.VentaId, item.Venta?.Cliente?.Nombre, item.Producto?.Nombre, item.Cantidad, item.PrecioUnitario.ToString("C2"), item.Subtotal.ToString("C2"));
        }

        private void Run(Action operation)
        {
            try
            {
                operation();
                RefreshData();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "No se pudo completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CreateCliente() => Run(() =>
        {
            if (!ShowClienteDialog(null, out var item)) return;
            service.SaveCliente(item);
        });

        private void EditCliente() => Run(() =>
        {
            var selected = Selected<Cliente>(clientesGrid);
            if (ShowClienteDialog(selected, out var item)) service.SaveCliente(item);
        });

        private void DeleteCliente() => Run(() =>
        {
            var item = Selected<Cliente>(clientesGrid);
            if (ConfirmDelete(item.Nombre)) service.DeleteCliente(item.Id);
        });

        private bool ShowClienteDialog(Cliente? current, out Cliente item)
        {
            using var dialog = new InputDialog(current is null ? "Registrar cliente" : "Editar cliente", [
                new("nombre", "Nombre", current?.Nombre), new("telefono", "Teléfono", current?.Telefono),
                new("email", "Correo electrónico", current?.Email), new("direccion", "Dirección", current?.Direccion)]);
            item = current ?? new Cliente();
            if (dialog.ShowDialog(this) != DialogResult.OK) return false;
            item.Nombre = dialog.TextValue("nombre"); item.Telefono = dialog.TextValue("telefono");
            item.Email = dialog.TextValue("email"); item.Direccion = dialog.TextValue("direccion");
            return true;
        }

        private void CreateProducto() => Run(() =>
        {
            if (ShowProductoDialog(null, out var item)) service.SaveProducto(item);
        });

        private void EditProducto() => Run(() =>
        {
            var selected = Selected<Producto>(productosGrid);
            if (ShowProductoDialog(selected, out var item)) service.SaveProducto(item);
        });

        private void DeleteProducto() => Run(() =>
        {
            var item = Selected<Producto>(productosGrid);
            if (ConfirmDelete(item.Nombre)) service.DeleteProducto(item.Id);
        });

        private bool ShowProductoDialog(Producto? current, out Producto item)
        {
            using var dialog = new InputDialog(current is null ? "Registrar producto" : "Editar producto", [
                new("codigo", "Código", current?.Codigo), new("nombre", "Nombre", current?.Nombre),
                new("categoria", "Categoría", current?.Categoria), new("talla", "Talla", current?.Talla),
                new("color", "Color", current?.Color), new("precio", "Precio", current?.Precio),
                new("existencia", "Existencia", current?.Existencia)]);
            item = current ?? new Producto();
            if (dialog.ShowDialog(this) != DialogResult.OK) return false;
            item.Codigo = dialog.TextValue("codigo"); item.Nombre = dialog.TextValue("nombre");
            item.Categoria = dialog.TextValue("categoria"); item.Talla = dialog.TextValue("talla"); item.Color = dialog.TextValue("color");
            item.Precio = ParseDecimal(dialog.TextValue("precio"), "precio");
            item.Existencia = ParseInt(dialog.TextValue("existencia"), "existencia");
            return true;
        }

        private void CreateEmpleado() => Run(() =>
        {
            if (ShowEmpleadoDialog(null, out var item)) service.SaveEmpleado(item);
        });

        private void EditEmpleado() => Run(() =>
        {
            var selected = Selected<Empleado>(empleadosGrid);
            if (ShowEmpleadoDialog(selected, out var item)) service.SaveEmpleado(item);
        });

        private void DeleteEmpleado() => Run(() =>
        {
            var item = Selected<Empleado>(empleadosGrid);
            if (ConfirmDelete(item.Nombre)) service.DeleteEmpleado(item.Id);
        });

        private bool ShowEmpleadoDialog(Empleado? current, out Empleado item)
        {
            using var dialog = new InputDialog(current is null ? "Registrar empleado" : "Editar empleado", [
                new("nombre", "Nombre", current?.Nombre), new("cargo", "Cargo", current?.Cargo),
                new("telefono", "Teléfono", current?.Telefono), new("email", "Correo electrónico", current?.Email)]);
            item = current ?? new Empleado();
            if (dialog.ShowDialog(this) != DialogResult.OK) return false;
            item.Nombre = dialog.TextValue("nombre"); item.Cargo = dialog.TextValue("cargo");
            item.Telefono = dialog.TextValue("telefono"); item.Email = dialog.TextValue("email");
            return true;
        }

        private void CreateVenta() => Run(() =>
        {
            var clientes = service.GetClientes(); var empleados = service.GetEmpleados(); var productos = service.GetProductos();
            if (clientes.Count == 0 || empleados.Count == 0 || productos.Count == 0)
                throw new InvalidOperationException("Antes de registrar una venta, cree al menos un cliente, un empleado y un producto.");
            using var dialog = new InputDialog("Registrar venta", [
                new("cliente", "Cliente", clientes[0].Id, clientes.Select(x => new SelectOption(x.Id, $"{x.Id} - {x.Nombre}")).ToList()),
                new("empleado", "Empleado", empleados[0].Id, empleados.Select(x => new SelectOption(x.Id, $"{x.Id} - {x.Nombre}")).ToList()),
                new("producto", "Producto", productos[0].Id, productos.Select(x => new SelectOption(x.Id, $"{x.Id} - {x.Nombre} (stock: {x.Existencia})")).ToList()),
                new("cantidad", "Cantidad", "1"), new("precio", "Precio unitario", productos[0].Precio), new("fecha", "Fecha", DateTime.Now, IsDate: true)]);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            service.CreateSale(dialog.SelectedId("cliente"), dialog.SelectedId("empleado"), dialog.SelectedId("producto"),
                ParseInt(dialog.TextValue("cantidad"), "cantidad"), ParseDecimal(dialog.TextValue("precio"), "precio"), dialog.DateValue("fecha"));
        });

        private void EditVenta() => Run(() =>
        {
            var venta = Selected<Venta>(ventasGrid); var clientes = service.GetClientes(); var empleados = service.GetEmpleados();
            using var dialog = new InputDialog("Editar venta", [
                new("cliente", "Cliente", venta.ClienteId, clientes.Select(x => new SelectOption(x.Id, $"{x.Id} - {x.Nombre}")).ToList()),
                new("empleado", "Empleado", venta.EmpleadoId, empleados.Select(x => new SelectOption(x.Id, $"{x.Id} - {x.Nombre}")).ToList()),
                new("fecha", "Fecha", venta.Fecha, IsDate: true)]);
            if (dialog.ShowDialog(this) == DialogResult.OK)
                service.UpdateVenta(new Venta { Id = venta.Id, ClienteId = dialog.SelectedId("cliente"), EmpleadoId = dialog.SelectedId("empleado"), Fecha = dialog.DateValue("fecha") });
        });

        private void DeleteVenta() => Run(() =>
        {
            var item = Selected<Venta>(ventasGrid);
            if (ConfirmDelete($"venta #{item.Id}")) service.DeleteVenta(item.Id);
        });

        private void CreateDetalle() => Run(() =>
        {
            if (ShowDetalleDialog(null, out var detalle)) service.SaveDetalle(detalle);
        });

        private void EditDetalle() => Run(() =>
        {
            var selected = Selected<DetalleVenta>(detallesGrid);
            if (ShowDetalleDialog(selected, out var detalle)) service.SaveDetalle(detalle);
        });

        private void DeleteDetalle() => Run(() =>
        {
            var item = Selected<DetalleVenta>(detallesGrid);
            if (ConfirmDelete($"detalle #{item.Id}")) service.DeleteDetalle(item.Id);
        });

        private bool ShowDetalleDialog(DetalleVenta? current, out DetalleVenta detalle)
        {
            var ventas = service.GetVentas(); var productos = service.GetProductos();
            if (ventas.Count == 0 || productos.Count == 0) throw new InvalidOperationException("Registre al menos una venta y un producto antes de agregar detalles.");
            using var dialog = new InputDialog(current is null ? "Agregar detalle" : "Editar detalle", [
                new("venta", "Venta", current?.VentaId ?? ventas[0].Id, ventas.Select(x => new SelectOption(x.Id, $"{x.Id} - {x.Cliente?.Nombre} ({x.Fecha:dd/MM/yyyy})")).ToList()),
                new("producto", "Producto", current?.ProductoId ?? productos[0].Id, productos.Select(x => new SelectOption(x.Id, $"{x.Id} - {x.Nombre} (stock: {x.Existencia})")).ToList()),
                new("cantidad", "Cantidad", current?.Cantidad ?? 1), new("precio", "Precio unitario", current?.PrecioUnitario ?? productos[0].Precio)]);
            detalle = current ?? new DetalleVenta();
            if (dialog.ShowDialog(this) != DialogResult.OK) return false;
            detalle.VentaId = dialog.SelectedId("venta"); detalle.ProductoId = dialog.SelectedId("producto");
            detalle.Cantidad = ParseInt(dialog.TextValue("cantidad"), "cantidad");
            detalle.PrecioUnitario = ParseDecimal(dialog.TextValue("precio"), "precio");
            return true;
        }

        private void GenerateReport()
        {
            try
            {
                var ventas = service.GetMonthlySales(periodoReporte.Value.Year, periodoReporte.Value.Month);
                reporteGrid.Rows.Clear();
                foreach (var venta in ventas) AddRow(reporteGrid, venta, venta.Id, venta.Fecha.ToString("dd/MM/yyyy HH:mm"), venta.Cliente?.Nombre, venta.Empleado?.Nombre, venta.Total.ToString("C2"));
                resumenReporte.Text = $"Ventas: {ventas.Count}    |    Total del mes: {ventas.Sum(x => x.Total):C2}";
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "No se pudo generar el reporte", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ConfirmDelete(string name) => MessageBox.Show(this, $"¿Desea eliminar {name}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        private static decimal ParseDecimal(string text, string field)
        {
            if (!decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.CurrentCulture, out var value))
                throw new InvalidOperationException($"Ingrese un valor numérico válido para {field}.");
            return value;
        }

        private static int ParseInt(string text, string field)
        {
            if (!int.TryParse(text, out var value)) throw new InvalidOperationException($"Ingrese un número entero válido para {field}.");
            return value;
        }
    }
}
