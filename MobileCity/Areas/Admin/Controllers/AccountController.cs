using Microsoft.AspNetCore.Mvc;
using MobileCity.Models;

namespace MobileCity.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly MobileCityDbContext _context;

        public AccountController(MobileCityDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Account/Login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var admin = _context.AdminUsers
                .FirstOrDefault(a => a.Username == username && a.Password == password);

            if (admin != null)
            {
                // Lưu session
                HttpContext.Session.SetString("AdminUser", admin.Username);

                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("AdminUser");
            return RedirectToAction("Login");
        }
    }
}









