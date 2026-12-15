using Microsoft.AspNetCore.Mvc;

namespace FloraGo.Web.Controllers;

public class CatalogoController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
