using System;
using System.Collections.Generic;

namespace Webbanhang.Models;

public partial class Order
{
    public int Id { get; set; }

    public string? UserId { get; set; }

    public decimal Total { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
