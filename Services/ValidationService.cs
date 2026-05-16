using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using library.Exceptions;
using library.Models;
using library.Repositories;

namespace library.Services;

/// <summary>
/// Service for validating business rules and constraints
/// </summary>
public class ValidationService
{
    private readonly MemberRepository _memberRepository;
    private readonly BookRepository _bookRepository;
    private readonly BookCopyRepository _bookCopyRepository;
    private readonly BorrowingRepository _borrowingRepository;
    private readonly FineRepository _fineRepository;

    // Configuration constants
    private const decimal MAX_FINE_LIMIT = 1000m;

    public ValidationService(
        MemberRepository memberRepository,
        BookRepository bookRepository,
        BookCopyRepository bookCopyRepository,
        BorrowingRepository borrowingRepository,
        FineRepository fineRepository)
    {
        _memberRepository = memberRepository;
        _bookRepository = bookRepository;
        _bookCopyRepository = bookCopyRepository;
        _borrowingRepository = borrowingRepository;
        _fineRepository = fineRepository;
    }

    /// <summary>
    /// Validates if member exists and is active
    /// </summary>
    public async Task<Member> ValidateMemberAsync(int memberId)
    {
        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member == null)
            throw new InvalidMemberException($"Member with ID {memberId} not found.");
        
        return member;
    }

    /// <summary>
    /// Validates if book exists
    /// </summary>
    public async Task<Book> ValidateBookAsync(int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new InvalidBookException($"Book with ID {bookId} not found.");
        
        return book;
    }

    /// <summary>
    /// Validates if book copy exists
    /// </summary>
    public async Task<BookCopy> ValidateBookCopyAsync(int bookCopyId)
    {
        var copy = await _bookCopyRepository.GetByIdAsync(bookCopyId);
        if (copy == null)
            throw new InvalidBookException($"Book copy with ID {bookCopyId} not found.");
        
        return copy;
    }

    /// <summary>
    /// Validates if available copy exists for a book
    /// </summary>
    public async Task<BookCopy> ValidateAvailableCopyAsync(int bookId)
    {
        var copies = await _bookCopyRepository.GetByBookIdAsync(bookId);
        
        var availableCopy = ((IEnumerable<BookCopy>)copies).FirstOrDefault(c => 
        {
            // A copy is available if it has no active borrowings (no borrowing without return)
            return c.Borrowings.All(b => b.Returns.Count > 0);
        });

        if (availableCopy == null)
            throw new NoAvailableCopyException($"No available copies for book ID {bookId}.");

        return availableCopy;
    }

    /// <summary>
    /// Validates borrowing limit for member
    /// </summary>
    public async Task ValidateBorrowingLimitAsync(int memberId)
    {
        var member = await _memberRepository.GetWithDetailsAsync(memberId);
        if (member == null)
            throw new InvalidMemberException($"Member with ID {memberId} not found.");

        var activeBorrowings = member.Borrowings
            .Where(b => b.Returns.Count == 0)
            .Count();

        if (activeBorrowings >= member.Membership.ActiveBorrowingsLimit)
            throw new BorrowingLimitExceededException(
                $"Member has reached borrowing limit ({member.Membership.ActiveBorrowingsLimit}).");
    }

    /// <summary>
    /// Validates if duplicate active borrowing exists
    /// </summary>
    public async Task ValidateDuplicateActiveBorrowingAsync(int memberId, int bookCopyId)
    {
        var activeBorrowings = await _borrowingRepository.FindAsync(b =>
            b.MemberId == memberId &&
            b.BookCopyId == bookCopyId &&
            b.Returns.Count == 0
        );

        if (activeBorrowings.Any())
            throw new DuplicateActiveBorrowingException(
                $"Member already has an active borrowing for this book copy.");
    }

    /// <summary>
    /// Validates if member has exceeded fine limit
    /// </summary>
    public async Task ValidateFineLimitAsync(int memberId)
    {
        var member = await _memberRepository.GetWithDetailsAsync(memberId);
        if (member == null)
            throw new InvalidMemberException($"Member with ID {memberId} not found.");

        var totalFine = 0m;
        foreach (var borrowing in member.Borrowings)
        {
            var borrowingFines = await _fineRepository.FindAsync(f => 
                f.Return.BorrowingId == borrowing.Id
            );
            totalFine += borrowingFines.Sum(f => f.Fine1 ?? 0);
        }

        if (totalFine >= MAX_FINE_LIMIT)
            throw new FineLimitExceededException(
                $"Member has exceeded maximum fine limit (₹{MAX_FINE_LIMIT}). Current fine: ₹{totalFine}");
    }
}
