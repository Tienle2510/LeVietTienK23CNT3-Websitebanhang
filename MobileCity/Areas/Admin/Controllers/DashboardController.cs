using Microsoft.AspNetCore.Mvc;
using MobileCity.Models;

namespace MobileCity.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly MobileCityDbContext _context;

        public DashboardController(MobileCityDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var stats = new
            {
                Products = _context.Products.Count(),
                Orders = _context.Orders.Count(),
                Users = _context.Users.Count(),
                News = _context.News.Count()
            };

            ViewBag.Stats = stats;
            return View();
        }
    }
}







