using System;
using System.Collections.Generic;
using library.Models.Enums;

namespace library.Models;

public partial class Member
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public MembershipStatus Status { get; set; } = MembershipStatus.active;

    public int MembershipId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();

    public virtual Membership Membership { get; set; } = null!;
}
