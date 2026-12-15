using Microsoft.AspNetCore.Mvc;

namespace CampusMarket1.Controllers;

public class ReviewsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}