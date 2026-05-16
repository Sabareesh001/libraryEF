namespace library.Models.Enums
{
    public enum BookCopyStatus
    {
        good,
        damaged,
        lost
    }

    public enum BorrowingStatus
    {
        borrowed,
        returned,
        overdue
    }

    public enum FineStatus
    {
        Unpaid,
        Paid,
        Waived
    }

    public enum MembershipStatus
    {
        active,
        inactive
    }
}