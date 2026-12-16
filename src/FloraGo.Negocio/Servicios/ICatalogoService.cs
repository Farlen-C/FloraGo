using System;
using System.Collections.Generic;
using System.Text;

using FloraGo.Modelos.Catalogo;

namespace FloraGo.Negocio.Servicios;

public interface ICatalogoService
{
    IReadOnlyList<string> ObtenerCategorias();
    IReadOnlyList<Producto> ObtenerProductos(string? categoria, string? busqueda);
    PuntoVenta ObtenerPuntoActual();
}