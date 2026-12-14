using Microsoft.AspNetCore.Mvc;
using CampusMarket1.Data;
using CampusMarket1.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket1.Controllers
{
    public class ListingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ListingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listings = await _context.Listings
                                         .Include(l => l.Seller)
                                         .Include(l => l.Category)
                                         .Where(l => l.ApprovalStatus == ApprovalStatus.Aprobata)
                                         .ToListAsync();

            ViewBag.Listings = listings;

            return View();
        }
    }
}