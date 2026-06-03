using System;
using System.Collections.Generic;

namespace RPT1.Models;

public partial class Project
{
    public Guid Id { get; set; }

    public string PrName { get; set; } = null!;

    public string PrDescription { get; set; } = null!;

    public DateTime? PrCDttm { get; set; }

    public string PrStatus { get; set; } = null!;

    public virtual ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();
}
