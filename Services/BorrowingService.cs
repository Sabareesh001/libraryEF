using System;
using System.Threading.Tasks;
using library.Contexts;
using library.Exceptions;
using library.Models;
using library.Repositories;
using Microsoft.EntityFrameworkCore;

namespace library.Services;

/// <summary>
/// Service for borrowing operations with EF Core transaction handling
/// </summary>
public class BorrowingService
{
    private readonly LibraryContext _context;
    private readonly BorrowingRepository _borrowingRepository;
    private readonly BookCopyRepository _bookCopyRepository;
    private readonly ValidationService _validationService;

    public BorrowingService(
        LibraryContext context,
        BorrowingRepository borrowingRepository,
        BookCopyRepository bookCopyRepository,
        ValidationService validationService)
    {
        _context = context;
        _borrowingRepository = borrowingRepository;
        _bookCopyRepository = bookCopyRepository;
        _validationService = validationService;
    }

    /// <summary>
    /// Borrows a book for a member with transaction handling
    /// Borrow duration is derived from the member's membership
    /// </summary>
    public async Task<Borrowing> BorrowBookAsync(int memberId, int bookId)
    {
        // Begin transaction
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // // 1. Validate member exists and has no fine limit exceeded
            await _validationService.ValidateMemberAsync(memberId);
            await _validationService.ValidateFineLimitAsync(memberId);

            // // 2. Validate borrowing limit not exceeded
            await _validationService.ValidateBorrowingLimitAsync(memberId);

            // // 3. Validate book exists
            await _validationService.ValidateBookAsync(bookId);

            // // 4. Get available copy for book
            var availableCopy = await _validationService.ValidateAvailableCopyAsync(bookId);

            // // 5. Check for duplicate active borrowing
            await _validationService.ValidateDuplicateActiveBorrowingAsync(memberId, availableCopy.Id);

            // // 6. Get member and their membership to fetch borrow days limit
            var member = await _context.Members.Include(m => m.Membership).FirstOrDefaultAsync(m => m.Id == memberId);
            if (member?.Membership == null)
                throw new LibraryException("Member or membership not found");

            // // 7. Create borrowing record with due date based on membership
            var borrowDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var dueDate = borrowDate.AddDays(member.Membership.BorrowDaysLimit);

            var borrowing = new Borrowing
            {
                MemberId = memberId,
                BookCopyId = availableCopy.Id,
                BorrowDate = borrowDate,
                DueDate = dueDate
            };

            // 7. Add and save borrowing
            var newBorrowing = await _borrowingRepository.AddAsync(borrowing);

            // Commit transaction
            await transaction.CommitAsync();
            return newBorrowing;
        }
        catch (Exception ex)
        {
            // Rollback transaction on any error
            await transaction.RollbackAsync();
            
            // Re-throw or wrap in TransactionException
            if (ex is LibraryException)
                throw;

            throw new TransactionException($"Borrowing transaction failed: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets active borrowings for a member
    /// </summary>
    public async Task<System.Collections.Generic.IEnumerable<Borrowing>> GetActiveBorrowingsAsync(int memberId)
    {
        await _validationService.ValidateMemberAsync(memberId);
        return await _borrowingRepository.GetByMemberIdAsync(memberId);
    }

    /// <summary>
    /// Gets overdue borrowings
    /// </summary>
    public async Task<System.Collections.Generic.IEnumerable<Borrowing>> GetOverdueBorrowingsAsync()
    {
        return await _borrowingRepository.GetOverdueBorrowingsAsync();
    }

    /// <summary>
    /// Gets borrowing by ID with complete details
    /// </summary>
    public async Task<Borrowing> GetBorrowingAsync(int borrowingId)
    {
        var borrowing = await _borrowingRepository.GetWithDetailsAsync(borrowingId);
        if (borrowing == null)
            throw new LibraryException($"Borrowing with ID {borrowingId} not found.");
        return borrowing;
    }
}
