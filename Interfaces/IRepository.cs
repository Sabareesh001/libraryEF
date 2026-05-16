using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace library.Interfaces;

/// <summary>
/// Generic repository interface providing a centralized contract for data access operations.
/// Supports CRUD operations and advanced querying for any entity type.
/// </summary>
/// <typeparam name="TEntity">The entity type managed by this repository</typeparam>
public interface IRepository<TEntity> where TEntity : class
{
    /// <summary>
    /// Gets an entity by its primary key.
    /// </summary>
    /// <param name="id">The primary key value</param>
    /// <returns>The entity if found; otherwise null</returns>
    Task<TEntity?> GetByIdAsync(object id);

    /// <summary>
    /// Gets all entities.
    /// </summary>
    /// <returns>A collection of all entities</returns>
    Task<IEnumerable<TEntity>> GetAllAsync();

    /// <summary>
    /// Gets entities that match the specified predicate.
    /// </summary>
    /// <param name="predicate">The filter condition</param>
    /// <returns>A collection of entities matching the condition</returns>
    Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Gets a single entity that matches the specified predicate.
    /// </summary>
    /// <param name="predicate">The filter condition</param>
    /// <returns>The first matching entity or null</returns>
    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Adds a new entity to the database.
    /// </summary>
    /// <param name="entity">The entity to add</param>
    /// <returns>The added entity</returns>
    Task<TEntity> AddAsync(TEntity entity);

    /// <summary>
    /// Adds multiple entities to the database.
    /// </summary>
    /// <param name="entities">The entities to add</param>
    /// <returns>The added entities</returns>
    Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    /// <param name="entity">The entity with updated values</param>
    /// <returns>The updated entity</returns>
    Task<TEntity> UpdateAsync(TEntity entity);

    /// <summary>
    /// Deletes an entity by its primary key.
    /// </summary>
    /// <param name="id">The primary key value</param>
    /// <returns>True if deletion was successful; otherwise false</returns>
    Task<bool> DeleteAsync(object id);

    /// <summary>
    /// Deletes a specific entity.
    /// </summary>
    /// <param name="entity">The entity to delete</param>
    /// <returns>True if deletion was successful; otherwise false</returns>
    Task<bool> DeleteAsync(TEntity entity);

    /// <summary>
    /// Deletes multiple entities matching the specified predicate.
    /// </summary>
    /// <param name="predicate">The filter condition</param>
    /// <returns>The number of entities deleted</returns>
    Task<int> DeleteRangeAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Checks if any entity matches the specified predicate.
    /// </summary>
    /// <param name="predicate">The filter condition</param>
    /// <returns>True if any entity matches; otherwise false</returns>
    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Counts the total number of entities.
    /// </summary>
    /// <returns>The count of all entities</returns>
    Task<int> CountAsync();

    /// <summary>
    /// Counts entities matching the specified predicate.
    /// </summary>
    /// <param name="predicate">The filter condition</param>
    /// <returns>The count of matching entities</returns>
    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Saves all pending changes to the database.
    /// </summary>
    /// <returns>The number of entities written to the database</returns>
    Task<int> SaveChangesAsync();
}
