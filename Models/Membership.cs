using System;
using System.Collections.Generic;

namespace library.Models;

public partial class Membership
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ActiveBorrowingsLimit { get; set; }

    public int BorrowDaysLimit { get; set; }

    public virtual ICollection<Member> Members { get; set; } = new List<Member>();
}
