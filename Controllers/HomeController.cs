using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StudShop.Models;

namespace StudShop.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shop/Index.cshtml");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
