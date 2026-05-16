using System;
using System.Collections.Generic;

namespace library.Models;

public partial class Return
{
    public int Id { get; set; }

    public DateOnly ReturnDate { get; set; }

    public int BorrowingId { get; set; }

    public virtual Borrowing Borrowing { get; set; } = null!;

    public virtual ICollection<Fine> Fines { get; set; } = new List<Fine>();
}
