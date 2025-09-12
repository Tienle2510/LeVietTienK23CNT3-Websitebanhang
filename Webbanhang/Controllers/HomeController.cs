using Microsoft.AspNetCore.Mvc;
using Webbanhang.Models;
using System.Linq;

namespace Webbanhang.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Lấy 8 sản phẩm mới nhất
            var products = _context.Products
                                   .OrderByDescending(p => p.CreatedAt)
                                   .Take(8)
                                   .ToList();

            return View(products); // Truyền sang view
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}

