using CafeteriaQr.Api.Data;
using CafeteriaQr.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

var configuredConnection = builder.Configuration.GetConnectionString("CafeteriaConnection");
const string localConnection = @"Server=(localdb)\MSSQLLocalDB;Database=cafeteria;Trusted_Connection=True;TrustServerCertificate=True;";
var connectionString = string.IsNullOrWhiteSpace(configuredConnection) ? localConnection : configuredConnection;
var connection = new SqlConnectionStringBuilder(connectionString);
if (!string.Equals(connection.DataSource, @"(localdb)\MSSQLLocalDB", StringComparison.OrdinalIgnoreCase)
    || !string.Equals(connection.InitialCatalog, "cafeteria", StringComparison.OrdinalIgnoreCase)
    || !connection.IntegratedSecurity)
{
    throw new InvalidOperationException("CafeQR requiere cafeteria en MSSQLLocalDB con autenticación de Windows.");
}

connection.Encrypt = SqlConnectionEncryptOption.Mandatory;
connection.TrustServerCertificate = true;
builder.Services.AddAntiforgery();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Events.OnValidatePrincipal = async contexto =>
    {
        if (ClientesService.Identificador(contexto.Principal!) is not null) return;
        contexto.RejectPrincipal();
        await contexto.HttpContext.SignOutAsync();
    };
    options.LoginPath = "/Pages/InicioSesion";
});

builder.Services.AddDbContext<CafeteriaDbContext>(options => options.UseSqlServer(connection.ConnectionString));
builder.Services.AddScoped<PedidosService>();
builder.Services.AddScoped<ClientesService>();
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();


