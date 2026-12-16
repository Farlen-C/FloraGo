using FloraGo.Web.Infraestructura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddFloraGoServicios();

builder.Services.AddRouting(opciones => opciones.LowercaseUrls = true);

// Fase 1: aquí se registran los servicios de demostración de FloraGo.Negocio.

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

// Las rutas del área (panel) van primero que la ruta por defecto.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Inicio}/{action=Index}/{id?}")
   .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Catalogo}/{action=Index}/{id?}")
   .WithStaticAssets();

app.Run();