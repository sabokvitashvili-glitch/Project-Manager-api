using System;
using System.Collections.Generic;

namespace RPT1.Models;

public partial class UserStatus
{
    public Guid Id { get; set; }

    public string Role { get; set; } = null!;

    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
}
