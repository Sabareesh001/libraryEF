using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Repository for Book entity operations.
/// Extends the generic Repository with Book-specific queries.
/// </summary>
public class BookRepository : Repository<Book>
{
    public BookRepository(LibraryContext context) : base(context)
    {
    }

    /// <summary>
    /// Gets books by category ID.
    /// </summary>
    public async Task<IEnumerable<Book>> GetBycategoryAsync(int categoryId)
    {
        return await _dbSet
            .Where(b => b.CategoryId == categoryId)
            .Include(b => b.Category)
            .ToListAsync();
    }

    /// <summary>
    /// Gets books by author name.
    /// </summary>
    public async Task<IEnumerable<Book>> GetByAuthorAsync(string author)
    {
        return await _dbSet
            .Where(b => b.Author.Contains(author))
            .ToListAsync();
    }

    /// <summary>
    /// Gets a book by ISBN.
    /// </summary>
    public async Task<Book?> GetByIsbnAsync(string isbn)
    {
        return await _dbSet
            .FirstOrDefaultAsync(b => b.Isbn == isbn);
    }

    /// <summary>
    /// Gets books with their category information.
    /// </summary>
    public async Task<IEnumerable<Book>> GetAllWithCategoryAsync()
    {
        return await _dbSet
            .Include(b => b.Category)
            .ToListAsync();
    }

    /// <summary>
    /// Gets books with their copies information.
    /// </summary>
    public async Task<IEnumerable<Book>> GetAllWithCopiesAsync()
    {
        return await _dbSet
            .Include(b => b.BookCopies)
            .ToListAsync();
    }
}
