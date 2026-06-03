using System;
using System.Collections.Generic;

namespace RPT1.Models;

public partial class Task
{
    public Guid Id { get; set; }

    public string TskName { get; set; } = null!;

    public string? Comment { get; set; }

    public string TskStatus { get; set; } = null!;

    public virtual ICollection<UserTask> UserTasks { get; set; } = new List<UserTask>();
}
