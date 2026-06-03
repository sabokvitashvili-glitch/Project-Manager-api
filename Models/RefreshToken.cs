using System;
using System.Collections.Generic;

namespace RPT1.Models;

public partial class RefreshToken
{
    public Guid Id { get; set; }

    public Guid? RToken { get; set; }

    public Guid? UsId { get; set; }

    public DateTime? RfsDttm { get; set; }

    public int Expires { get; set; }

    public virtual User? Us { get; set; }
}
