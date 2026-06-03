using System;
using System.Collections.Generic;

namespace RPT1.Models;

public partial class UserTask
{
    public Guid Id { get; set; }

    public Guid TskId { get; set; }

    public Guid TskUsId { get; set; }

    public Guid TskPrId { get; set; }

    public virtual Task Tsk { get; set; } = null!;

    public virtual UserProject TskPr { get; set; } = null!;

    public virtual User TskUs { get; set; } = null!;
}
