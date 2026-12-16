using FloraGo.Negocio.Demo;
using FloraGo.Negocio.Servicios;

namespace FloraGo.Web.Infraestructura;

public static class ServiciosExtensions
{
    public static IServiceCollection AddFloraGoServicios(this IServiceCollection servicios)
    {
        servicios.AddScoped<ICatalogoService, CatalogoDemoService>();
        return servicios;
    }
}