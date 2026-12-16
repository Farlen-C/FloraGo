using System.Globalization;

namespace FloraGo.Web.Infraestructura;

public static class Formato
{
    public static string Colones(decimal monto) =>
        "₡" + monto.ToString("#,##0", CultureInfo.InvariantCulture).Replace(',', '\u00A0');
}