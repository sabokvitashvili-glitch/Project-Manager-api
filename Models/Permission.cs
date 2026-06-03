using System;
using System.Collections.Generic;

namespace RPT1.Models;

public partial class Permission
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid StatusId { get; set; }

    public DateTime? PcDttm { get; set; }

    public virtual UserStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
