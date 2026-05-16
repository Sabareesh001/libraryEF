using System;
using System.Threading.Tasks;
using library.Contexts;
using library.Exceptions;
using library.Models;
using library.Models.Enums;
using library.Repositories;
using Microsoft.EntityFrameworkCore;

namespace library.Services;

/// <summary>
/// Service for handling book returns and fine calculations
/// </summary>
public class ReturnService
{
    private readonly LibraryContext _context;
    private readonly ReturnRepository _returnRepository;
    private readonly BorrowingRepository _borrowingRepository;
    private readonly FineRepository _fineRepository;
    private readonly BookCopyRepository _bookCopyRepository;

    // Configuration: Fine per day in Rupees
    private const decimal FINE_PER_DAY = 10m;

    public ReturnService(
        LibraryContext context,
        ReturnRepository returnRepository,
        BorrowingRepository borrowingRepository,
        FineRepository fineRepository,
        BookCopyRepository bookCopyRepository)
    {
        _context = context;
        _returnRepository = returnRepository;
        _borrowingRepository = borrowingRepository;
        _fineRepository = fineRepository;
        _bookCopyRepository = bookCopyRepository;
    }

    /// <summary>
    /// Returns a book with automatic fine calculation
    /// </summary>
    public async Task<Return> ReturnBookAsync(int borrowingId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Get borrowing record
            var borrowing = await _borrowingRepository.GetWithDetailsAsync(borrowingId);
            if (borrowing == null)
                throw new LibraryException($"Borrowing with ID {borrowingId} not found.");

            // 2. Check if already returned
            if (borrowing.Returns.Count > 0)
                throw new LibraryException($"Book has already been returned on {borrowing.Returns.First().ReturnDate}.");

            // 3. Create return record
            var returnDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var returnRecord = new Return
            {
                BorrowingId = borrowingId,
                ReturnDate = returnDate
            };

            // 4. Update borrowing status to "returned"
            borrowing.Status = BorrowingStatus.returned;
            await _borrowingRepository.UpdateAsync(borrowing);

            // 5. Calculate and create fine if overdue
            var fine = CalculateFine(borrowing.DueDate, returnDate);
            
            // Add return record
            var newReturn = await _returnRepository.AddAsync(returnRecord);

            // 6. Create fine record if applicable
            if (fine > 0)
            {
                var fineRecord = new Fine
                {
                    Fine1 = fine,
                    ReturnId = newReturn.Id,
                    Status = FineStatus.Unpaid
                };
                await _fineRepository.AddAsync(fineRecord);
            }

            // 7. Commit transaction
            await transaction.CommitAsync();

            return newReturn;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            
            if (ex is LibraryException)
                throw;

            throw new TransactionException($"Return transaction failed: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Calculates fine based on delay
    /// </summary>
    public decimal CalculateFine(DateOnly? dueDate, DateOnly returnDate)
    {
        if (dueDate == null || returnDate <= dueDate)
            return 0m;

        var delayDays = (returnDate.ToDateTime(TimeOnly.MinValue) - dueDate.Value.ToDateTime(TimeOnly.MinValue)).Days;
        return delayDays * FINE_PER_DAY;
    }

    /// <summary>
    /// Gets delay in days for a borrowing
    /// </summary>
    public int GetDelayDays(DateOnly? dueDate)
    {
        if (dueDate == null)
            return 0;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (today <= dueDate.Value)
            return 0;

        return (today.ToDateTime(TimeOnly.MinValue) - dueDate.Value.ToDateTime(TimeOnly.MinValue)).Days;
    }

    /// <summary>
    /// Gets all returns
    /// </summary>
    public async Task<System.Collections.Generic.IEnumerable<Return>> GetAllReturnsAsync()
    {
        return await _returnRepository.GetAllWithBorrowingsAsync();
    }

    /// <summary>
    /// Gets returns by borrowing ID
    /// </summary>
    public async Task<System.Collections.Generic.IEnumerable<Return>> GetReturnsByBorrowingAsync(int borrowingId)
    {
        return await _returnRepository.GetByBorrowingIdAsync(borrowingId);
    }

    /// <summary>
    /// Gets return details by ID
    /// </summary>
    public async Task<Return> GetReturnAsync(int returnId)
    {
        var returnRecord = await _returnRepository.GetWithDetailsAsync(returnId);
        if (returnRecord == null)
            throw new LibraryException($"Return record with ID {returnId} not found.");
        return returnRecord;
    }

    /// <summary>
    /// Gets returns in a date range
    /// </summary>
    public async Task<System.Collections.Generic.IEnumerable<Return>> GetReturnsByDateRangeAsync(
        DateOnly startDate, DateOnly endDate)
    {
        return await _returnRepository.GetByDateRangeAsync(startDate, endDate);
    }
}
