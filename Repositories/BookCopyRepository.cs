using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Repository for BookCopy entity operations.
/// </summary>
public class BookCopyRepository : Repository<BookCopy>
{
    public BookCopyRepository(LibraryContext context) : base(context)
    {
    }

    /// <summary>
    /// Gets book copies by book ID.
    /// </summary>
    public async Task<IEnumerable<BookCopy>> GetByBookIdAsync(int bookId)
    {
        return await _dbSet
            .Where(bc => bc.Book == bookId)
            .Include(bc => bc.BookNavigation)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a book copy by serial number.
    /// </summary>
    public async Task<BookCopy?> GetBySerialNumberAsync(string serialNumber)
    {
        return await _dbSet
            .Include(bc => bc.BookNavigation)
            .FirstOrDefaultAsync(bc => bc.SerialNumber == serialNumber);
    }

    /// <summary>
    /// Gets all book copies with their book information.
    /// </summary>
    public async Task<IEnumerable<BookCopy>> GetAllWithBooksAsync()
    {
        return await _dbSet
            .Include(bc => bc.BookNavigation)
            .ToListAsync();
    }

    /// <summary>
    /// Gets book copies with their borrowing history.
    /// </summary>
    public async Task<IEnumerable<BookCopy>> GetAllWithBorrowingsAsync()
    {
        return await _dbSet
            .Include(bc => bc.Borrowings)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a book copy with complete information.
    /// </summary>
    public async Task<BookCopy?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(bc => bc.BookNavigation)
            .Include(bc => bc.Borrowings)
            .FirstOrDefaultAsync(bc => bc.Id == id);
    }
}
