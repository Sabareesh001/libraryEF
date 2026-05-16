using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Repository for BookCategory entity operations.
/// </summary>
public class BookCategoryRepository : Repository<BookCategory>
{
    public BookCategoryRepository(LibraryContext context) : base(context)
    {
    }

    /// <summary>
    /// Gets a category by name.
    /// </summary>
    public async Task<BookCategory?> GetByNameAsync(string name)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => c.Name == name);
    }

    /// <summary>
    /// Gets categories with their associated books.
    /// </summary>
    public async Task<IEnumerable<BookCategory>> GetAllWithBooksAsync()
    {
        return await _dbSet
            .Include(c => c.Books)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a category with all its books.
    /// </summary>
    public async Task<BookCategory?> GetWithBooksAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Books)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
