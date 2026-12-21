namespace Hotel.Domain;

/// <summary>
/// Defines asynchronous CRUD operations for entities.
/// </summary>
/// <typeparam name="TEntity">The type of entity managed by the repository.</typeparam>
/// <typeparam name="TKey">The type of key used to identify an entity.</typeparam>
public interface IRepository<TEntity, TKey>
{
    /// <summary>
    /// Creates a new entity.
    /// </summary>
    /// <param name="entity">The entity to create.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the created entity.</returns>
    public Task<TEntity> Create(TEntity entity);

    /// <summary>
    /// Reads an entity by its ID.
    /// </summary>
    /// <param name="entityId">The ID of the entity to read.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the read entity or null if not found.</returns>
    public Task<TEntity?> Read(TKey entityId);

    /// <summary>
    /// Reads all entities.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of all entities.</returns>
    public Task<IList<TEntity>> ReadAll();

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the updated entity.</returns>
    public Task<TEntity> Update(TEntity entity);

    /// <summary>
    /// Deletes an entity by its ID.
    /// </summary>
    /// <param name="entityId">The ID of the entity to delete.</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates whether the deletion was successful.</returns>
    public Task<bool> Delete(TKey entityId);
}
