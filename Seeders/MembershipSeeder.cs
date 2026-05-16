using System;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Seeders;

/// <summary>
/// Seeder for initial membership types
/// </summary>
public class MembershipSeeder
{
    private readonly LibraryContext _context;

    public MembershipSeeder(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Seeds membership types into the database
    /// </summary>
    public async Task SeedAsync()
    {
        // Check if data already exists
        var existingMemberships = await _context.Memberships.CountAsync();
        if (existingMemberships > 0)
        {
            Console.WriteLine("Memberships already exist. Skipping seeding.");
            return;
        }

        var memberships = new[]
        {
            new Membership
            {
                Name = "Basic",
                ActiveBorrowingsLimit = 2,
                BorrowDaysLimit = 7
            },
            new Membership
            {
                Name = "Student",
                ActiveBorrowingsLimit = 3,
                BorrowDaysLimit = 10
            },
            new Membership
            {
                Name = "Premium",
                ActiveBorrowingsLimit = 5,
                BorrowDaysLimit = 15
            }
        };

        await _context.Memberships.AddRangeAsync(memberships);
        await _context.SaveChangesAsync();

        Console.WriteLine("✓ Memberships seeded successfully:");
        foreach (var membership in memberships)
        {
            Console.WriteLine($"  - {membership.Name}: {membership.ActiveBorrowingsLimit} books, {membership.BorrowDaysLimit} days");
        }
    }
}
