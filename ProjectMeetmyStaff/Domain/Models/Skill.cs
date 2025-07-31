using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Skill
{
    public int SkillId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<WorkerSkill> WorkerSkills { get; set; } = new List<WorkerSkill>();
}
