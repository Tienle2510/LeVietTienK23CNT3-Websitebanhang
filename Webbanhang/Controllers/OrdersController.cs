using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Webbanhang.Models;
using Webbanhang.Helpers;

namespace Webbanhang.Controllers
{
    [Authorize] // chỉ cho user đăng nhập mới checkout
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ... Các action CRUD bạn đã có ở trên

        // GET: Orders/Checkout
        public IActionResult Checkout()
        {
            // Lấy giỏ hàng từ session (hoặc DB tuỳ bạn)
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "Giỏ hàng đang trống!";
                return RedirectToAction("Index", "Cart");
            }

            var order = new Order
            {
                CreatedAt = DateTime.Now,
                Status = "Pending",
                Total = cart.Sum(c => c.Quantity * c.Price)
            };

            return View(order); // hiển thị form nhập địa chỉ, thông tin giao hàng
        }

        // POST: Orders/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart");
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "Giỏ hàng đang trống!";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid) return View(order);

            // Lưu Order
            order.CreatedAt = DateTime.Now;
            order.Status = "Pending";
            order.Total = cart.Sum(c => c.Quantity * c.Price);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Lưu OrderItems
            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                };
                _context.OrderItems.Add(orderItem);
            }
            await _context.SaveChangesAsync();

            // Xoá giỏ hàng
            HttpContext.Session.Remove("Cart");

            TempData["Message"] = "Đặt hàng thành công!";
            return RedirectToAction(nameof(Details), new { id = order.Id });
        }

        // POST: Orders/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            _context.Update(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
