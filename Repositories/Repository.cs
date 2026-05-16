using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using library.Contexts;
using library.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace library.Repositories;

/// <summary>
/// Generic repository implementation providing data access operations for any entity type.
/// Uses Entity Framework Core for database operations.
/// </summary>
/// <typeparam name="TEntity">The entity type managed by this repository</typeparam>
public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly LibraryContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public Repository(LibraryContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<TEntity>();
    }

    /// <summary>
    /// Gets an entity by its primary key.
    /// </summary>
    public virtual async Task<TEntity?> GetByIdAsync(object id)
    {
        return await _dbSet.FindAsync(id);
    }

    /// <summary>
    /// Gets all entities.
    /// </summary>
    public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    /// <summary>
    /// Gets entities that match the specified predicate.
    /// </summary>
    public virtual async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    /// <summary>
    /// Gets a single entity that matches the specified predicate.
    /// </summary>
    public virtual async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await _dbSet.FirstOrDefaultAsync(predicate);
    }

    /// <summary>
    /// Adds a new entity to the database.
    /// </summary>
    public virtual async Task<TEntity> AddAsync(TEntity entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        await _dbSet.AddAsync(entity);
        await SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Adds multiple entities to the database.
    /// </summary>
    public virtual async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities)
    {
        if (entities == null)
            throw new ArgumentNullException(nameof(entities));

        var entityList = entities.ToList();
        await _dbSet.AddRangeAsync(entityList);
        await SaveChangesAsync();
        return entityList;
    }

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    public virtual async Task<TEntity> UpdateAsync(TEntity entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        _dbSet.Update(entity);
        await SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Deletes an entity by its primary key.
    /// </summary>
    public virtual async Task<bool> DeleteAsync(object id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null)
            return false;

        _dbSet.Remove(entity);
        await SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Deletes a specific entity.
    /// </summary>
    public virtual async Task<bool> DeleteAsync(TEntity entity)
    {
        if (entity == null)
            return false;

        _dbSet.Remove(entity);
        await SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Deletes multiple entities matching the specified predicate.
    /// </summary>
    public virtual async Task<int> DeleteRangeAsync(Expression<Func<TEntity, bool>> predicate)
    {
        var entities = await _dbSet.Where(predicate).ToListAsync();
        if (entities.Count == 0)
            return 0;

        _dbSet.RemoveRange(entities);
        await SaveChangesAsync();
        return entities.Count;
    }

    /// <summary>
    /// Checks if any entity matches the specified predicate.
    /// </summary>
    public virtual async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await _dbSet.AnyAsync(predicate);
    }

    /// <summary>
    /// Counts the total number of entities.
    /// </summary>
    public virtual async Task<int> CountAsync()
    {
        return await _dbSet.CountAsync();
    }

    /// <summary>
    /// Counts entities matching the specified predicate.
    /// </summary>
    public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await _dbSet.CountAsync(predicate);
    }

    /// <summary>
    /// Saves all pending changes to the database.
    /// </summary>
    public virtual async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
