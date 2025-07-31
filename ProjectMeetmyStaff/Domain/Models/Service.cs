using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Service
{
    public int SId { get; set; }

    public int? WorkerId { get; set; }

    public string? ServiceName { get; set; }

    public string? Location { get; set; }

    public int? CId { get; set; }

    public virtual Customer? CIdNavigation { get; set; }

    public virtual Worker? Worker { get; set; }
}
