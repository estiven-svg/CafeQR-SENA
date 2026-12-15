# CaféQR

CaféQR es una aplicación web de autoservicio para cafeterías, desarrollada como proyecto formativo del SENA. Permite consultar el menú, filtrar y buscar productos, guardar favoritos, seleccionar una mesa disponible, registrar un pedido y consultar el historial de la cuenta.

## Tecnologías

- C# y ASP.NET Core MVC con vistas Razor. El destino de compilación es `net10.0`.
- SDK de .NET `11.0.100`, con política `latestPatch` en `global.json`.
- Entity Framework Core 10.0.3 con el proveedor de SQL Server.
- SQL Server Express LocalDB y autenticación integrada de Windows.
- JavaScript, CSS y recursos estáticos servidos por la aplicación. Swagger documenta la API.

## Estructura

- `CafeQR.sln` y `CafeQR.csproj` contienen la solución y su único proyecto web.
- `Controllers/` contiene las rutas de la interfaz y la API.
- `Data/` contiene el contexto EF Core y los scripts SQL complementarios.
- `DTOs/`, `Models/` y `Services/` contienen los contratos, entidades y lógica de negocio.
- `Views/` contiene las vistas Razor y sus componentes compartidos.
- `wwwroot/` contiene estilos, JavaScript, bibliotecas con sus licencias, el logo y las fotos del catálogo.
- `Properties/launchSettings.json` define el perfil de ejecución `CafeQR`.
- `database/CafeQR-instalacion.sql` crea la base inicial.
- `Program.cs`, `appsettings*.json` y `global.json` contienen la configuración de la aplicación y el SDK.

## Requisitos

Instala Visual Studio en Windows con la carga de trabajo de ASP.NET y desarrollo web, el SDK de .NET especificado en `global.json` y SQL Server Express LocalDB con la instancia `MSSQLLocalDB`. Para ejecutar el instalador SQL usa `sqlcmd` o SQL Server Management Studio (SSMS). NuGet necesita acceso a las fuentes de paquetes para una primera restauración.

## Preparar la base de datos

Para una instalación nueva, abre PowerShell en la carpeta que contiene `CafeQR.sln` y ejecuta:

```powershell
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -d master -b -f 65001 -i '.\database\CafeQR-instalacion.sql'
```

En SSMS, conéctate a `(localdb)\MSSQLLocalDB` con autenticación de Windows. Abre el script, activa **Consulta → Modo SQLCMD** y ejecútalo completo.

El instalador crea `cafeteria` con las siete tablas de la aplicación, cinco categorías, quince productos con sus rutas de imagen y diez mesas. Clientes, pedidos, detalles y favoritos quedan vacíos. Las imágenes se sirven desde `wwwroot/images/products/`. Si ya existe una base llamada `cafeteria`, el instalador se detiene. Los scripts de `Data/` son complementos para esquemas anteriores. Una instalación nueva ya contiene sus cambios. El proyecto no tiene migraciones de EF Core.

## Conexión

La configuración predeterminada usa `(localdb)\MSSQLLocalDB`, la base `cafeteria` y la cuenta de Windows que ejecuta la aplicación. Con esa configuración puedes iniciar sin editar archivos. La aplicación valida el servidor, la base y la autenticación integrada en el arranque.

Si necesitas declarar explícitamente el valor local, usa User Secrets en lugar de añadirlo a los archivos publicados:

```powershell
dotnet user-secrets set "ConnectionStrings:CafeteriaConnection" 'Server=(localdb)\MSSQLLocalDB;Database=cafeteria;Trusted_Connection=True;TrustServerCertificate=True;' --project .\CafeQR.csproj
```

## Restaurar y ejecutar

1. Abre `CafeQR.sln` en Visual Studio.
2. Restaura los paquetes NuGet si Visual Studio no lo hace automáticamente. Desde la carpeta de la solución puedes ejecutar `dotnet restore .\CafeQR.sln`.
3. Selecciona **CafeQR** como proyecto de inicio y como perfil de ejecución.
4. Pulsa **F5**. El perfil abre la bienvenida en [localhost:5090/Pages/Bienvenida](http://localhost:5090/Pages/Bienvenida).

Desde PowerShell también puedes ejecutar:

```powershell
dotnet run --project .\CafeQR.csproj --launch-profile CafeQR
```

- [Estado de SQL Server](http://localhost:5090/api/sistema/estado) debe indicar la base `cafeteria`.
- [Catálogo](http://localhost:5090/Pages/Categorias) permite verificar los productos y sus imágenes.
- [Swagger](http://localhost:5090/swagger) muestra los endpoints de la API.

Si el diagnóstico falla, comprueba la instancia LocalDB y los permisos de tu cuenta de Windows. Si el diagnóstico funciona pero el catálogo no carga, comprueba que se haya ejecutado el instalador completo. Para probar los pedidos, registra una cuenta local desde la pantalla de registro.

