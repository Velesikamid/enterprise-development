using Hotel.Domain.Data;
using Hotel.Domain.Model;

namespace Hotel.Domain.Tests;

/// <summary>
/// Тестовые данные
/// </summary>
public class HotelFixture
{
    /// <summary>
    /// Типы номеров
    /// </summary>
    public List<RoomType> RoomTypes { get; } = DataSeeder.RoomTypes;

    /// <summary>
    /// Номера
    /// </summary>
    public List<Room> Rooms { get; } = DataSeeder.Rooms;

    /// <summary>
    /// Клиенты
    /// </summary>
    public List<Client> Clients { get; } = DataSeeder.Clients;

    /// <summary>
    /// Бронирования
    /// </summary>
    public List<Booking> Bookings { get; } = DataSeeder.Bookings;
}