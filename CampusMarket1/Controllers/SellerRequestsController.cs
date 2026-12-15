using Microsoft.AspNetCore.Mvc;

namespace CampusMarket1.Controllers;

public class SellerRequestsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}