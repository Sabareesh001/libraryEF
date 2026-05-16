using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Contexts;
using library.Models;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Repository for Membership entity operations.
/// </summary>
public class MembershipRepository : Repository<Membership>
{
    public MembershipRepository(LibraryContext context) : base(context)
    {
    }

    /// <summary>
    /// Gets a membership by name.
    /// </summary>
    public async Task<Membership?> GetByNameAsync(string name)
    {
        return await _dbSet
            .FirstOrDefaultAsync(m => m.Name == name);
    }

    /// <summary>
    /// Gets all memberships with their associated members.
    /// </summary>
    public async Task<IEnumerable<Membership>> GetAllWithMembersAsync()
    {
        return await _dbSet
            .Include(m => m.Members)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a membership with all its members.
    /// </summary>
    public async Task<Membership?> GetWithMembersAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Members)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    /// <summary>
    /// Gets member count for each membership.
    /// </summary>
    public async Task<Dictionary<string, int>> GetMembershipStatsAsync()
    {
        return await _dbSet
            .Include(m => m.Members)
            .ToDictionaryAsync(
                m => m.Name,
                m => m.Members.Count
            );
    }
}
