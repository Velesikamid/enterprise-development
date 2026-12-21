using Hotel.Domain;
using Hotel.Domain.Data;
using Hotel.Domain.Model;

namespace Hotel.Infrastructure.InMemory;

/// <summary>
/// Provides in-memory storage operations for bookings.
/// </summary>
/// <remarks>Bookings are stored for the lifetime of the repository instance.</remarks>
public class BookingInMemoryRepository : IRepository<Booking, long>
{
    /// <summary>
    /// Stores the bookings maintained in memory.
    /// </summary>
    private readonly List<Booking> _bookings = [.. DataSeeder.Bookings];

    /// <summary>
    /// Creates a booking and adds it to the in-memory collection.
    /// </summary>
    /// <param name="entity">The booking to add.</param>
    /// <returns>A task that contains the created booking.</returns>
    public Task<Booking> Create(Booking entity)
    {
        _bookings.Add(entity);
        return Task.FromResult(entity);
    }

    /// <summary>
    /// Deletes the booking with the specified identifier.
    /// </summary>
    /// <param name="entityId">The identifier of the booking to delete.</param>
    /// <returns>A task that returns <see langword="true"/> when the booking is deleted; otherwise, <see langword="false"/>.</returns>
    public Task<bool> Delete(long entityId)
    {
        Booking? booking = Read(entityId).Result;
        if (booking == null)
            return Task.FromResult(false);

        var result = _bookings.Remove(booking);
        return Task.FromResult(result);
    }

    /// <summary>
    /// Retrieves a booking by its identifier.
    /// </summary>
    /// <param name="entityId">The identifier of the booking to retrieve.</param>
    /// <returns>A task that returns the matching booking, or <see langword="null" /> if no booking has the specified identifier.</returns>
    public Task<Booking?> Read(long entityId) => Task.FromResult(_bookings.FirstOrDefault(b => b.Id == entityId));

    /// <summary>
    /// Retrieves all bookings.
    /// </summary>
    /// <returns>A task that returns a list of all bookings.</returns>
    public Task<IList<Booking>> ReadAll() => Task.FromResult<IList<Booking>>([.. _bookings]);

    /// <summary>
    /// Replaces an existing booking with the specified booking.
    /// </summary>
    /// <remarks>The booking is replaced using its identifier.</remarks>
    /// <param name="entity">The booking to update.</param>
    /// <returns>A task that represents the asynchronous operation and contains the updated booking.</returns>
    public Task<Booking> Update(Booking entity)
    {
        Delete(entity.Id);
        Create(entity);
        return Task.FromResult(entity);
    }
}
