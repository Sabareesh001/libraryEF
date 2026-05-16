using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Repository for Member entity operations.
/// </summary>
public class MemberRepository : Repository<Member>
{
    public MemberRepository(LibraryContext context) : base(context)
    {
    }

    /// <summary>
    /// Gets a member by email.
    /// </summary>
    public async Task<Member?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .Include(m => m.Membership)
            .FirstOrDefaultAsync(m => m.Email == email);
    }

    /// <summary>
    /// Gets a member by phone number.
    /// </summary>
    public async Task<Member?> GetByPhoneAsync(string phone)
    {
        return await _dbSet
            .Include(m => m.Membership)
            .FirstOrDefaultAsync(m => m.Phone == phone);
    }

    /// <summary>
    /// Gets members by membership type.
    /// </summary>
    public async Task<IEnumerable<Member>> GetByMembershipIdAsync(int membershipId)
    {
        return await _dbSet
            .Where(m => m.MembershipId == membershipId)
            .Include(m => m.Membership)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all members with their membership information.
    /// </summary>
    public async Task<IEnumerable<Member>> GetAllWithMembershipAsync()
    {
        return await _dbSet
            .Include(m => m.Membership)
            .ToListAsync();
    }

    /// <summary>
    /// Gets member with complete information including borrowing history.
    /// </summary>
    public async Task<Member?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Membership)
            .Include(m => m.Borrowings)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    /// <summary>
    /// Gets members by name (partial match).
    /// </summary>
    public async Task<IEnumerable<Member>> GetByNameAsync(string name)
    {
        return await _dbSet
            .Where(m => m.Name.Contains(name))
            .Include(m => m.Membership)
            .ToListAsync();
    }
}
