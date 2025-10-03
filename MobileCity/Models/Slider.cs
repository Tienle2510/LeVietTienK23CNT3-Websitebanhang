using System;
using System.Collections.Generic;

namespace MobileCity.Models;

public partial class Slider
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? ImageUrl { get; set; }

    public string? Link { get; set; }

    public DateTime? CreatedAt { get; set; }
}
