using Microsoft.AspNetCore.Mvc;

namespace CampusMarket1.Controllers;

public class FavoritesController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}