using Microsoft.AspNetCore.Mvc;
using CampusMarket1.Data;
using CampusMarket1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace CampusMarket1.Controllers
{
    public class ListingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ListingsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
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

        // GET: Listings/New
        [Authorize]
        public async Task<IActionResult> New()
        {
            Listing listing = new Listing();

            ViewBag.Categories = await GetAllCategories();

            return View(listing);
        }

        // POST: Listings/New
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> New(Listing listing)
        {
            listing.SellerId = _userManager.GetUserId(User)!;

            if (string.IsNullOrEmpty(listing.SellerId))
            {
                return Challenge();
            }

            if (ModelState.IsValid)
            {
                _context.Listings.Add(listing);
                await _context.SaveChangesAsync();

                TempData["message"] = "Anunțul a fost adăugat cu succes!";
                TempData["messageType"] = "alert-success";

                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Categories = await GetAllCategories();

                return View(listing);
            }
        }

        [NonAction]
        public async Task<IEnumerable<SelectListItem>> GetAllCategories()
        {
            var selectList = new List<SelectListItem>();

            var categories = await (from cat in _context.Categories
                                    orderby cat.CategoryName
                                    select cat).ToListAsync();

            foreach (var category in categories)
            {
                selectList.Add(new SelectListItem
                {
                    Value = category.Id.ToString(),
                    Text = category.CategoryName
                });
            }

            return selectList;
        }
    }
}
