using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class WorkerSkill
{
    public int Id { get; set; }

    public int? SkillId { get; set; }

    public int? WorkerId { get; set; }

    public virtual Skill? Skill { get; set; }

    public virtual Worker? Worker { get; set; }
}
