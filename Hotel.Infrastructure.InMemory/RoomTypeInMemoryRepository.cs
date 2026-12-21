using Hotel.Domain;
using Hotel.Domain.Data;
using Hotel.Domain.Model;

namespace Hotel.Infrastructure.InMemory;

/// <summary>
/// Provides an in-memory repository for storing and managing room types.
/// </summary>
public class RoomTypeInMemoryRepository : IRepository<RoomType, long>
{
    /// <summary>
    /// Stores the room types maintained in memory.
    /// </summary>
    private readonly List<RoomType> _roomTypes = [.. DataSeeder.RoomTypes];

    /// <summary>
    /// Creates a room type and adds it to the in-memory collection.
    /// </summary>
    /// <param name="entity">The room type to add.</param>
    /// <returns>A task that contains the created room type.</returns>
    public Task<RoomType> Create(RoomType entity)
    {
        _roomTypes.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Deletes the room type with the specified identifier.
    /// </summary>
    /// <param name="entityId">The identifier of the room type to delete.</param>
    /// <returns>A task that returns <see langword="true"/> when the room type is deleted; otherwise, <see langword="false"/>.</returns>
    public Task<bool> Delete(long entityId)
    {
        RoomType? roomType = Read(entityId).Result;
        if (roomType == null)
            return Task.FromResult(false);

        var result = _roomTypes.Remove(roomType);
        return Task.FromResult(result);
    }

    /// <summary>
    /// Retrieves a room type by its identifier.
    /// </summary>
    /// <param name="entityId">The identifier of the room type to retrieve.</param>
    /// <returns>A task that returns the matching room type, or <see langword="null" /> if no room type has the specified identifier.</returns>
    public Task<RoomType?> Read(long entityId) => Task.FromResult(_roomTypes.FirstOrDefault(rt => rt.Id == entityId));

    /// <summary>
    /// Retrieves all room types.
    /// </summary>
    /// <returns>A task that returns a list of all room types.</returns>
    public Task<IList<RoomType>> ReadAll() => Task.FromResult<IList<RoomType>>([.. _roomTypes]);

    /// <summary>
    /// Replaces an existing room type with the specified room type.
    /// </summary>
    /// <remarks>The room type is replaced using its identifier.</remarks>
    /// <param name="entity">The room type to update.</param>
    /// <returns>A task that represents the asynchronous operation and contains the updated room type.</returns>
    public Task<RoomType> Update(RoomType entity)
    {
        Delete(entity.Id);
        Create(entity);
        return Task.FromResult(entity);
    }
}
