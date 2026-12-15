using Microsoft.AspNetCore.Mvc;

namespace CampusMarket1.Controllers;

public class CartController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}