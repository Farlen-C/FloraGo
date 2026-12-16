using System;
using System.Collections.Generic;
using System.Text;
using FloraGo.Modelos.Catalogo;
using FloraGo.Negocio.Servicios;

namespace FloraGo.Negocio.Demo;

/// <summary>
/// Datos ficticios tomados del prototipo 
/// </summary>
public class CatalogoDemoService : ICatalogoService
{
    private static readonly List<Producto> Productos =
    [
        new() { Id = 1, Nombre = "Ramo de rosas rojas", Categoria = "Ramos", Precio = 12500, UnidadesDisponibles = 8 },
        new() { Id = 2, Nombre = "Girasoles x3", Categoria = "Ramos", Precio = 6000, UnidadesDisponibles = 15 },
        new() { Id = 3, Nombre = "Tulipanes mixtos", Categoria = "Ramos", Precio = 15000, UnidadesDisponibles = 2 },
        new() { Id = 4, Nombre = "Arreglo primaveral", Categoria = "Arreglos", Precio = 18900, UnidadesDisponibles = 5 },
        // Los dos siguientes no salen en Figma: son de relleno para que el filtro "Plantas" no quede vacío.
        new() { Id = 5, Nombre = "Suculenta en maceta", Categoria = "Plantas", Precio = 4500, UnidadesDisponibles = 12 },
        new() { Id = 6, Nombre = "Orquídea blanca", Categoria = "Plantas", Precio = 21000, UnidadesDisponibles = 4 },
    ];

    public IReadOnlyList<string> ObtenerCategorias() => ["Ramos", "Arreglos", "Plantas", "Otros"];

    public IReadOnlyList<Producto> ObtenerProductos(string? categoria, string? busqueda)
    {
        IEnumerable<Producto> consulta = Productos;

        if (!string.IsNullOrWhiteSpace(categoria))
            consulta = consulta.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(busqueda))
            consulta = consulta.Where(p => p.Nombre.Contains(busqueda.Trim(), StringComparison.OrdinalIgnoreCase));

        return consulta.ToList();
    }

    public PuntoVenta ObtenerPuntoActual() => new() { Id = 1, Nombre = "Mall San Pedro" };
}