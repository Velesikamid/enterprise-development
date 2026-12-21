using Hotel.Domain;
using Hotel.Domain.Data;
using Hotel.Domain.Model;

namespace Hotel.Infrastructure.InMemory;

/// <summary>
/// Provides an in-memory repository for managing <see cref="Client"/> entities.
/// </summary>
public class ClientInMemoryRepository : IRepository<Client, long>
{
    /// <summary>
    /// Stores the clients maintained in memory.
    /// </summary>
    private readonly List<Client> _clients = [.. DataSeeder.Clients];

    /// <summary>
    /// Creates a client and adds it to the in-memory collection.
    /// </summary>
    /// <param name="entity">The client to add.</param>
    /// <returns>A task that contains the created client.</returns>
    public Task<Client> Create(Client entity)
    {
        _clients.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Deletes the client with the specified identifier.
    /// </summary>
    /// <param name="entityId">The identifier of the client to delete.</param>
    /// <returns>A task that returns <see langword="true"/> when the client is deleted; otherwise, <see langword="false"/>.</returns>
    public Task<bool> Delete(long entityId)
    {
        Client? client = Read(entityId).Result;
        if (client == null)
            return Task.FromResult(false);

        var result = _clients.Remove(client);
        return Task.FromResult(result);
    }

    /// <summary>
    /// Retrieves a client by its identifier.
    /// </summary>
    /// <param name="entityId">The identifier of the client to retrieve.</param>
    /// <returns>A task that returns the matching client, or <see langword="null" /> if no client has the specified identifier.</returns>
    public Task<Client?> Read(long entityId) => Task.FromResult(_clients.FirstOrDefault(c => c.Id == entityId));

    /// <summary>
    /// Retrieves all clients.
    /// </summary>
    /// <returns>A task that returns a list of all clients.</returns>
    public Task<IList<Client>> ReadAll() => Task.FromResult<IList<Client>>([.. _clients]);

    /// <summary>
    /// Replaces an existing client with the specified client.
    /// </summary>
    /// <remarks>The client is replaced using its identifier.</remarks>
    /// <param name="entity">The client to update.</param>
    /// <returns>A task that represents the asynchronous operation and contains the updated client.</returns>
    public Task<Client> Update(Client entity)
    {
        Delete(entity.Id);
        Create(entity);
        return Task.FromResult(entity);
    }
}
