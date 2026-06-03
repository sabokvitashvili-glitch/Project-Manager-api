using System;
using System.Collections.Generic;

namespace RPT1.Models;

public partial class UserProject
{
    public Guid Id { get; set; }

    public Guid PrId { get; set; }

    public Guid UsId { get; set; }

    public virtual Project Pr { get; set; } = null!;

    public virtual User Us { get; set; } = null!;

    public virtual ICollection<UserTask> UserTasks { get; set; } = new List<UserTask>();
}
