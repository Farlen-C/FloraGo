namespace FloraGo.Web.ViewModels;

public class CatalogoViewModel
{
    public required string PuntoActual { get; init; }
    public required IReadOnlyList<string> Categorias { get; init; }
    public string CategoriaActiva { get; init; } = "Todos";
    public string? Busqueda { get; init; }
    public required IReadOnlyList<ProductoCardViewModel> Productos { get; init; }
}