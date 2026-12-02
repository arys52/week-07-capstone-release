using Microsoft.AspNetCore.Mvc;

namespace StudentDirectory.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index() => View();

    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View();
    }
}
