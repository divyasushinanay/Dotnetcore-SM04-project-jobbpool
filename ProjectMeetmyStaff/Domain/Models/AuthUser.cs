using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class AuthUser
{
    public int Uid { get; set; }

    public string? Role { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Admin> Admins { get; set; } = new List<Admin>();

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
}
