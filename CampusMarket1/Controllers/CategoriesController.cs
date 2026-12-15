using Microsoft.AspNetCore.Mvc;

namespace CampusMarket1.Controllers
{
    public class CategoriesController : Controller
    {
        // GET: CategoriesController
        public IActionResult Index()
        {
            return View();
        }

    }
}
