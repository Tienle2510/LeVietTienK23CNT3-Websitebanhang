using System;
using System.Collections.Generic;

namespace Webbanhang.Models;

public partial class RepairRequest
{
    public int Id { get; set; }

    public string? CustomerName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? DeviceModel { get; set; }

    public string? ProblemDescription { get; set; }

    public DateTime? RequestedAt { get; set; }

    public string? Status { get; set; }
}
