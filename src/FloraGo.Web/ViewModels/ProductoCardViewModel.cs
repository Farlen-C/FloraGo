namespace FloraGo.Web.ViewModels;

public class ProductoCardViewModel
{
    public required string Nombre { get; init; }
    public required string PrecioTexto { get; init; }
    public required string DisponibilidadTexto { get; init; }
    public bool PocasUnidades { get; init; }
}