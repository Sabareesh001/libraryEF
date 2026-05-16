using System;
using System.Collections.Generic;
using library.Models.Enums;

namespace library.Models;

public partial class BookCopy
{
    public int Id { get; set; }

    public int Book { get; set; }

    public string SerialNumber { get; set; } = null!;

    public BookCopyStatus Status { get; set; } = BookCopyStatus.good;

    public virtual Book BookNavigation { get; set; } = null!;

    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
