using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Repository for Fine entity operations.
/// </summary>
public class FineRepository : Repository<Fine>
{
    public FineRepository(LibraryContext context) : base(context)
    {
    }

    /// <summary>
    /// Gets fines by return ID.
    /// </summary>
    public async Task<IEnumerable<Fine>> GetByReturnIdAsync(int returnId)
    {
        return await _dbSet
            .Where(f => f.ReturnId == returnId)
            .Include(f => f.Return)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all unpaid fines.
    /// </summary>
    public async Task<IEnumerable<Fine>> GetUnpaidFinesAsync()
    {
        return await _dbSet
            .Include(f => f.Return)
            .ToListAsync();
    }

    /// <summary>
    /// Gets total fine amount.
    /// </summary>
    public async Task<decimal> GetTotalFinesAsync()
    {
        return await _dbSet
            .SumAsync(f => f.Fine1 ?? 0);
    }

    /// <summary>
    /// Gets total fine amount for a specific return.
    /// </summary>
    public async Task<decimal> GetTotalFinesForReturnAsync(int returnId)
    {
        return await _dbSet
            .Where(f => f.ReturnId == returnId)
            .SumAsync(f => f.Fine1 ?? 0);
    }

    /// <summary>
    /// Gets fine with complete details.
    /// </summary>
    public async Task<Fine?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(f => f.Return)
            .Include(f => f.Return.Borrowing)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    /// <summary>
    /// Gets fines by borrowing ID.
    /// </summary>
    public async Task<IEnumerable<Fine>> GetByBorrowingIdAsync(int borrowingId)
    {
        var allFines = await _dbSet
            .Include(f => f.Return)
            .ToListAsync();

        return allFines.Where(f => f.Return.BorrowingId == borrowingId);
    }
}
