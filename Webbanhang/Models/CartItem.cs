using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webbanhang.Models
{
    [NotMapped]   // ngăn EF cố gắng tạo bảng cho class này
    public class CartItem
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? Image { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal Total => Price * Quantity;
    }
}
