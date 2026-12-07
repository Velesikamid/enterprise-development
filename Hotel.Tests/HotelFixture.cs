using Hotel.Domain.Data;
using Hotel.Domain.Entities;

namespace Hotel.Tests;

/// <summary>
/// Тестовые данные
/// </summary>
public class HotelFixture
{
    /// <summary>
    /// Типы номеров
    /// </summary>
    public List<RoomType> RoomTypes { get; } = DataSeed.RoomTypes;

    /// <summary>
    /// Номера
    /// </summary>
    public List<Room> Rooms { get; } = DataSeed.Rooms;

    /// <summary>
    /// Клиенты
    /// </summary>
    public List<Client> Clients { get; } = DataSeed.Clients;

    /// <summary>
    /// Бронирования
    /// </summary>
    public List<Booking> Bookings { get; } = DataSeed.Bookings;
}
