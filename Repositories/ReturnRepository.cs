using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Repository for Return entity operations.
/// </summary>
public class ReturnRepository : Repository<Return>
{
    public ReturnRepository(LibraryContext context) : base(context)
    {
    }

    /// <summary>
    /// Gets returns by borrowing ID.
    /// </summary>
    public async Task<IEnumerable<Return>> GetByBorrowingIdAsync(int borrowingId)
    {
        return await _dbSet
            .Where(r => r.BorrowingId == borrowingId)
            .Include(r => r.Borrowing)
            .ToListAsync();
    }

    /// <summary>
    /// Gets returns within a date range.
    /// </summary>
    public async Task<IEnumerable<Return>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate)
    {
        return await _dbSet
            .Where(r => r.ReturnDate >= startDate && r.ReturnDate <= endDate)
            .Include(r => r.Borrowing)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all returns with borrowing details.
    /// </summary>
    public async Task<IEnumerable<Return>> GetAllWithBorrowingsAsync()
    {
        return await _dbSet
            .Include(r => r.Borrowing)
            .ToListAsync();
    }

    /// <summary>
    /// Gets return with complete details including fines.
    /// </summary>
    public async Task<Return?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(r => r.Borrowing)
            .Include(r => r.Fines)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    /// <summary>
    /// Gets total number of returns in a month.
    /// </summary>
    public async Task<int> GetReturnsCountByMonthAsync(int year, int month)
    {
        return await _dbSet
            .Where(r => r.ReturnDate.Year == year && r.ReturnDate.Month == month)
            .CountAsync();
    }
}
