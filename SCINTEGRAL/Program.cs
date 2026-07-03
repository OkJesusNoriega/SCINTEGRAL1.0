using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.DatosUsuarios;
using Microsoft.AspNetCore.Authentication.Cookies;
using QuestPDF.Infrastructure;

// Registrar la licencia gratuita de QuestPDF
QuestPDF.Settings.License = LicenseType.Community;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configuración de sesiones
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configuración del sistema de sesiones por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Pantalla a la que redirige si no ha iniciado sesión
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20); // Tiempo de expiración de la sesión
    });

// Conexion con nuestra carpeta .json donde viene la conexión hacia la base de datos SQL SERVER

// 1. BD de SC Integral (Información Remota)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("SCintegral")));

// 2. BD de Usuarios (Local / Creación de Cuentas)
builder.Services.AddDbContext<UsuariosDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("USUARIOS")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
