using Microsoft.AspNetCore.Mvc;

namespace CafeQr.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => Redirect("/Pages/Bienvenida");

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}

