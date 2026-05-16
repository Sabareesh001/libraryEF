using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Repository for Borrowing entity operations.
/// </summary>
public class BorrowingRepository : Repository<Borrowing>
{
    public BorrowingRepository(LibraryContext context) : base(context)
    {
    }

    /// <summary>
    /// Gets borrowings by member ID.
    /// </summary>
    public async Task<IEnumerable<Borrowing>> GetByMemberIdAsync(int memberId)
    {
        return await _dbSet
            .Where(b => b.MemberId == memberId)
            .Include(b => b.BookCopy)
            .Include(b => b.Member)
            .ToListAsync();
    }

    /// <summary>
    /// Gets borrowings by book copy ID.
    /// </summary>
    public async Task<IEnumerable<Borrowing>> GetByBookCopyIdAsync(int bookCopyId)
    {
        return await _dbSet
            .Where(b => b.BookCopyId == bookCopyId)
            .Include(b => b.Member)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all active borrowings (not yet returned).
    /// </summary>
    public async Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync()
    {
        return await _dbSet
            .Where(b => b.Returns.Count == 0)
            .Include(b => b.BookCopy)
            .Include(b => b.Member)
            .ToListAsync();
    }

    /// <summary>
    /// Gets overdue borrowings based on due date.
    /// </summary>
    public async Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await _dbSet
            .Where(b => b.DueDate < today && b.Returns.Count == 0)
            .Include(b => b.BookCopy)
            .Include(b => b.Member)
            .ToListAsync();
    }

    /// <summary>
    /// Gets borrowing with complete details.
    /// </summary>
    public async Task<Borrowing?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(b => b.BookCopy)
            .Include(b => b.Member)
            .Include(b => b.Returns)
            .FirstOrDefaultAsync(b => b.Id == id);
    }
}
