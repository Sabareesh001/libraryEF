using System;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Seeders;

/// <summary>
/// Seeder for initial book categories
/// </summary>
public class BookCategorySeeder
{
    private readonly LibraryContext _context;

    public BookCategorySeeder(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Seeds book categories into the database
    /// </summary>
    public async Task SeedAsync()
    {
        // Check if data already exists
        var existingCategories = await _context.BookCategories.CountAsync();
        if (existingCategories > 0)
        {
            Console.WriteLine("Book categories already exist. Skipping seeding.");
            return;
        }

        var categories = new[]
        {
            new BookCategory { Name = "Fiction" },
            new BookCategory { Name = "Science Fiction" },
            new BookCategory { Name = "Mystery" },
            new BookCategory { Name = "Romance" },
            new BookCategory { Name = "Thriller" },
            new BookCategory { Name = "Non-Fiction" },
            new BookCategory { Name = "Biography" },
            new BookCategory { Name = "History" },
            new BookCategory { Name = "Technology" },
            new BookCategory { Name = "Self-Help" },
            new BookCategory { Name = "Poetry" },
            new BookCategory { Name = "Children" },
            new BookCategory { Name = "Education" },
            new BookCategory { Name = "Business" },
            new BookCategory { Name = "Science" }
        };

        await _context.BookCategories.AddRangeAsync(categories);
        await _context.SaveChangesAsync();

        Console.WriteLine("✓ Book categories seeded successfully:");
        foreach (var category in categories)
        {
            Console.WriteLine($"  - {category.Name}");
        }
    }
}
