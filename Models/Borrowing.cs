using System;
using System.Collections.Generic;
using library.Models.Enums;

namespace library.Models;

public partial class Borrowing
{
    public int Id { get; set; }

    public int BookCopyId { get; set; }

    public int MemberId { get; set; }

    public DateOnly BorrowDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public BorrowingStatus Status { get; set; } = BorrowingStatus.borrowed;

    public virtual BookCopy BookCopy { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;

    public virtual ICollection<Return> Returns { get; set; } = new List<Return>();
}
