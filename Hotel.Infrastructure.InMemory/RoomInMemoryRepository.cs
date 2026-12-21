using Hotel.Domain;
using Hotel.Domain.Data;
using Hotel.Domain.Model;

namespace Hotel.Infrastructure.InMemory;

/// <summary>
/// Provides an in-memory repository for storing and managing rooms.
/// </summary>
public class RoomInMemoryRepository : IRepository<Room, long>
{
    /// <summary>
    /// Stores the rooms maintained in memory.
    /// </summary>
    private readonly List<Room> _rooms = [.. DataSeeder.Rooms];

    /// <summary>
    /// Creates a room and adds it to the in-memory collection.
    /// </summary>
    /// <param name="entity">The room to add.</param>
    /// <returns>A task that contains the created room.</returns>
    public Task<Room> Create(Room entity)
    {
        _rooms.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Deletes the room with the specified identifier.
    /// </summary>
    /// <param name="entityId">The identifier of the room to delete.</param>
    /// <returns>A task that returns <see langword="true"/> when the room is deleted; otherwise, <see langword="false"/>.</returns>
    public Task<bool> Delete(long entityId)
    {
        Room? room = Read(entityId).Result;
        if (room == null)
            return Task.FromResult(false);

        var result = _rooms.Remove(room);
        return Task.FromResult(result);
    }

    /// <summary>
    /// Retrieves a room by its identifier.
    /// </summary>
    /// <param name="entityId">The identifier of the room to retrieve.</param>
    /// <returns>A task that returns the matching room, or <see langword="null" /> if no room has the specified identifier.</returns>
    public Task<Room?> Read(long entityId) => Task.FromResult(_rooms.FirstOrDefault(r => r.Id == entityId));

    /// <summary>
    /// Retrieves all rooms.
    /// </summary>
    /// <returns>A task that returns a list of all rooms.</returns>
    public Task<IList<Room>> ReadAll() => Task.FromResult<IList<Room>>([.. _rooms]);

    /// <summary>
    /// Replaces an existing room with the specified room.
    /// </summary>
    /// <remarks>The room is replaced using its identifier.</remarks>
    /// <param name="entity">The room to update.</param>
    /// <returns>A task that represents the asynchronous operation and contains the updated room.</returns>
    public Task<Room> Update(Room entity)
    {
        Delete(entity.Id);
        Create(entity);
        return Task.FromResult(entity);
    }
}
