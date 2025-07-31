using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Admin
{
    public int AdminId { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public int? Uid { get; set; }

    public virtual AuthUser? UidNavigation { get; set; }
}
