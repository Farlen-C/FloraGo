using FloraGo.Modelos.Catalogo;
using FloraGo.Negocio.Servicios;
using FloraGo.Web.Infraestructura;
using FloraGo.Web.ViewModels;

using Microsoft.AspNetCore.Mvc;

namespace FloraGo.Web.Controllers;

public class CatalogoController : Controller
{
    private const string TodasLasCategorias = "Todos";
    private const int UmbralPocasUnidades = 2;

    private readonly ICatalogoService _catalogo;

    public CatalogoController(ICatalogoService catalogo) => _catalogo = catalogo;

    public IActionResult Index(string? categoria, string? q)
    {
        var activa = string.IsNullOrWhiteSpace(categoria) ? TodasLasCategorias : categoria;
        var filtro = activa == TodasLasCategorias ? null : activa;

        var modelo = new CatalogoViewModel
        {
            PuntoActual = _catalogo.ObtenerPuntoActual().Nombre,
            Categorias = _catalogo.ObtenerCategorias(),
            CategoriaActiva = activa,
            Busqueda = q,
            Productos = _catalogo.ObtenerProductos(filtro, q).Select(Mapear).ToList()
        };

        return View(modelo);
    }

    private static ProductoCardViewModel Mapear(Producto p) => new()
    {
        Nombre = p.Nombre,
        PrecioTexto = Formato.Colones(p.Precio),
        PocasUnidades = p.UnidadesDisponibles <= UmbralPocasUnidades,
        DisponibilidadTexto = p.UnidadesDisponibles <= UmbralPocasUnidades
            ? $"Últimas {p.UnidadesDisponibles} u."
            : $"Disponible · {p.UnidadesDisponibles} u."
    };
}