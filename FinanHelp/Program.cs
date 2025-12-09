using Microsoft.EntityFrameworkCore;
using FinanHelp.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de Datos
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<FinanHelpContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Autenticación con Cookies (Mejor que Session para Login)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Index"; // Si no está logueado, lo manda al Home (donde está el modal)
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    // Error 500 (Servidor): Redirige al archivo estático
    app.UseExceptionHandler("/errors/500.html");

    // Error 404 (No encontrado): Redirige al archivo estático
    app.UseStatusCodePagesWithReExecute("/errors/404.html");

    app.UseHsts();
}
app.UseExceptionHandler("/errors/500.html");
app.UseStatusCodePagesWithReExecute("/errors/404.html");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // ¡Importante! Activa el Login
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); // Arranca en Home/Index (Tu portada)

app.Run();

