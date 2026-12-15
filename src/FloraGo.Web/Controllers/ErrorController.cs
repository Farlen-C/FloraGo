using Microsoft.AspNetCore.Mvc;

namespace FloraGo.Web.Controllers;

public class ErrorController : Controller
{
    [Route("error")]
    public IActionResult Index() => View();
}