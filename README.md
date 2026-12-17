# Sistema de ventas para tienda de ropa

Aplicación de escritorio WinForms en C# con Entity Framework Core y SQLite para administrar clientes, productos, empleados, ventas y detalles de venta.

## Requisitos

- .NET 10 SDK
- Windows (Windows Forms)

## Ejecución

Abra `Evaluacion Parcial II.slnx` en Visual Studio o ejecute:

```powershell
dotnet run --project "Evaluacion Parcial II\Evaluacion Parcial II.csproj"
```

La base de datos `ventas.db` se crea automáticamente en `%LOCALAPPDATA%\TiendaRopaVentas` al iniciar la aplicación.

## Capas

- `Domain`: entidades y relaciones del negocio.
- `Data`: contexto de Entity Framework Core y configuración de SQLite.
- `Services`: operaciones de persistencia, validaciones y reglas de negocio.
- `Forms`: controles reutilizables para captura de datos.
- `Form1`: interfaz de escritorio para administrar registros y consultar reportes mensuales.

## Funcionalidad

- CRUD de clientes, productos, empleados, ventas y detalles de venta.
- Creación de ventas con validación de existencias; las ventas y cambios de detalles actualizan el inventario dentro de transacciones.
- El total de una venta se calcula a partir de sus detalles.
- Reporte mensual con cantidad de ventas e importe total.

## Versionamiento

El proyecto incluye `.gitignore` para excluir artefactos generados y archivos locales. Para publicarlo en un servidor Git, configure el remoto correspondiente con `git remote add origin <URL>` y publique la rama principal.

<img width="997" height="398" alt="Captura de pantalla 2026-12-17 123008" src="https://github.com/user-attachments/assets/7b077552-9933-47ba-be8d-2fe0c234132d" />
<img width="973" height="310" alt="Captura de pantalla 2026-12-17 122930" src="https://github.com/user-attachments/assets/4f525f84-3e4e-4fc6-b584-7f0dcd864364" />
<img width="975" height="432" alt="Captura de pantalla 2026-12-17 122832" src="https://github.com/user-attachments/assets/73b4ced9-e89e-49a3-865c-4c43106dbbe6" />
<img width="802" height="155" alt="Captura de pantalla 2026-12-16 151403" src="https://github.com/user-attachments/assets/c22adc17-1040-42bc-826c-778266e784e6" />

