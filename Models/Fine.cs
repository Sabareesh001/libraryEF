using System;
using System.Collections.Generic;
using library.Models.Enums;

namespace library.Models;

public partial class Fine
{
    public int Id { get; set; }

    public decimal? Fine1 { get; set; }

    public int ReturnId { get; set; }

    public FineStatus Status { get; set; } = FineStatus.Unpaid;

    public virtual Return Return { get; set; } = null!;
}
