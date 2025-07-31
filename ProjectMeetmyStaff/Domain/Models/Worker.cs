using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Worker
{
    public int WorkerId { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public string? Address { get; set; }

    public string? PhoneNo { get; set; }

    public string? Photo { get; set; }

    public string? IdProof { get; set; }

    public string? Location { get; set; }

    public string? Status { get; set; }

    public int? Uid { get; set; }

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();

    public virtual AuthUser? UidNavigation { get; set; }

    public virtual ICollection<WorkerSkill> WorkerSkills { get; set; } = new List<WorkerSkill>();
}
