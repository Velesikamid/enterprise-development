using Hotel.Domain.Model;
using Hotel.Shared;

namespace Hotel.Domain.Data;

/// <summary>
/// Класс для первичного наполнения коллекций данными
/// </summary>
public static class DataSeeder
{
    /// <summary>
    /// Типы номеров
    /// </summary>
    public static readonly List<RoomType> RoomTypes =
    [
        new RoomType { Id = 1, Category = RoomCategory.Economy, Square = 10m, BedNumber = 1, HasBathroom = false, Price = 1000m },
        new RoomType { Id = 2, Category = RoomCategory.Economy, Square = 12m, BedNumber = 1, HasBathroom = false, Price = 2000m },
        new RoomType { Id = 3, Category = RoomCategory.Economy, Square = 14m, BedNumber = 1, HasBathroom = false, Price = 2500m },
        new RoomType { Id = 4, Category = RoomCategory.Standard, Square = 20m, BedNumber = 2, HasBathroom = false, Price = 4000m },
        new RoomType { Id = 5, Category = RoomCategory.Standard, Square = 22m, BedNumber = 2, HasBathroom = false, Price = 4500m },
        new RoomType { Id = 6, Category = RoomCategory.Standard, Square = 25m, BedNumber = 2, HasBathroom = false, Price = 5000m },
        new RoomType { Id = 7, Category = RoomCategory.Deluxe, Square = 30m, BedNumber = 3, HasBathroom = true, Price = 8000m },
        new RoomType { Id = 8, Category = RoomCategory.Deluxe, Square = 32m, BedNumber = 3, HasBathroom = true, Price = 8500m },
        new RoomType { Id = 9, Category = RoomCategory.Deluxe, Square = 35m, BedNumber = 3, HasBathroom = true, Price = 9000m },
        new RoomType { Id = 10, Category = RoomCategory.Suite, Square = 45m, BedNumber = 4, HasBathroom = true, Price = 15000m },
        new RoomType { Id = 11, Category = RoomCategory.Suite, Square = 48m, BedNumber = 4, HasBathroom = true, Price = 18000m },
        new RoomType { Id = 12, Category = RoomCategory.Suite, Square = 50m, BedNumber = 4, HasBathroom = true, Price = 20000m },
        new RoomType { Id = 13, Category = RoomCategory.Presidential, Square = 100m, BedNumber = 5, HasBathroom = true, Price = 50000m },
        new RoomType { Id = 14, Category = RoomCategory.Presidential, Square = 120m, BedNumber = 5, HasBathroom = true, Price = 75000m },
        new RoomType { Id = 15, Category = RoomCategory.Presidential, Square = 150m, BedNumber = 5, HasBathroom = true, Price = 100000m }
    ];

    /// <summary>
    /// Номера
    /// </summary>
    public static readonly List<Room> Rooms =
    [
        new Room { Id = 1, Number = 101, Floor = 1, HasBalcony = false, Type = RoomTypes[0] },
        new Room { Id = 2, Number = 102, Floor = 1, HasBalcony = false, Type = RoomTypes[1] },
        new Room { Id = 3, Number = 103, Floor = 1, HasBalcony = false, Type = RoomTypes[2] },
        new Room { Id = 4, Number = 201, Floor = 2, HasBalcony = false, Type = RoomTypes[3] },
        new Room { Id = 5, Number = 202, Floor = 2, HasBalcony = false, Type = RoomTypes[4] },
        new Room { Id = 6, Number = 203, Floor = 2, HasBalcony = false, Type = RoomTypes[5] },
        new Room { Id = 7, Number = 301, Floor = 3, HasBalcony = false, Type = RoomTypes[6] },
        new Room { Id = 8, Number = 302, Floor = 3, HasBalcony = false, Type = RoomTypes[7] },
        new Room { Id = 9, Number = 303, Floor = 3, HasBalcony = false, Type = RoomTypes[8] },
        new Room { Id = 10, Number = 401, Floor = 4, HasBalcony = true, Type = RoomTypes[9] },
        new Room { Id = 11, Number = 402, Floor = 4, HasBalcony = true, Type = RoomTypes[10] },
        new Room { Id = 12, Number = 403, Floor = 4, HasBalcony = true, Type = RoomTypes[11] },
        new Room { Id = 13, Number = 501, Floor = 5, HasBalcony = true, Type = RoomTypes[12] },
        new Room { Id = 14, Number = 502, Floor = 5, HasBalcony = true, Type = RoomTypes[13] },
        new Room { Id = 15, Number = 503, Floor = 5, HasBalcony = true, Type = RoomTypes[14] }
    ];

    /// <summary>
    /// Клиенты
    /// </summary>
    public static readonly List<Client> Clients =
    [
        new Client { Id = 1, PassportNumber = "1234567890", LastName = "Иванов", FirstName = "Иван", Patronymic = "Иванович", BirthDate = new DateTime(1990, 1, 1), Citizenship = "РФ" },
        new Client { Id = 2, PassportNumber = "0987654321", LastName = "Петров", FirstName = "Петр", Patronymic = "Петрович", BirthDate = new DateTime(1985, 5, 15), Citizenship = "РФ" },
        new Client { Id = 3, PassportNumber = "1122334455", LastName = "Сидоров", FirstName = "Сидор", Patronymic = "Сидорович", BirthDate = new DateTime(1995, 10, 20), Citizenship = "РФ" },
        new Client { Id = 4, PassportNumber = "5544332211", LastName = "Козлов", FirstName = "Константин", Patronymic = "Константинович", BirthDate = new DateTime(1988, 3, 10), Citizenship = "РФ" },
        new Client { Id = 5, PassportNumber = "AB123456", LastName = "Smith", FirstName = "John", BirthDate = new DateTime(1992, 7, 25), Citizenship = "USA" },
        new Client { Id = 6, PassportNumber = "C01234567", LastName = "Müller", FirstName = "Hans", BirthDate = new DateTime(1980, 12, 5), Citizenship = "Germany" },
        new Client { Id = 7, PassportNumber = "PA9876543", LastName = "Dupont", FirstName = "Pierre", BirthDate = new DateTime(1988, 3, 10), Citizenship = "France" },
        new Client { Id = 8, PassportNumber = "YA7654321", LastName = "Garcia", FirstName = "Carlos", BirthDate = new DateTime(1992, 7, 25), Citizenship = "Spain" },
        new Client { Id = 9, PassportNumber = "N4567890", LastName = "Tanaka", FirstName = "Hiroshi", BirthDate = new DateTime(1980, 12, 5), Citizenship = "Japan" },
        new Client { Id = 10, PassportNumber = "K9876543", LastName = "Lee", FirstName = "Michael", BirthDate = new DateTime(1990, 8, 12), Citizenship = "Canada" },
        new Client { Id = 11, PassportNumber = "4512789632", LastName = "Новикова", FirstName = "Анна", Patronymic = "Сергеевна", BirthDate = new DateTime(1997, 2, 18), Citizenship = "РФ" },
        new Client { Id = 12, PassportNumber = "7812456390", LastName = "Васильев", FirstName = "Дмитрий", Patronymic = "Алексеевич", BirthDate = new DateTime(1987, 9, 3), Citizenship = "РФ" },
        new Client { Id = 13, PassportNumber = "PZ453621", LastName = "Bernard", FirstName = "Julie", BirthDate = new DateTime(1994, 4, 22), Citizenship = "France" },
        new Client { Id = 14, PassportNumber = "TX893214", LastName = "Brown", FirstName = "Emma", BirthDate = new DateTime(1991, 11, 9), Citizenship = "UK" },
        new Client { Id = 15, PassportNumber = "JM6723451", LastName = "Kim", FirstName = "Jisoo", BirthDate = new DateTime(1996, 6, 30), Citizenship = "South Korea" }
    ];

    /// <summary>
    /// Бронирования
    /// </summary>
    public static readonly List<Booking> Bookings =
    [
        new Booking { Id = 1, ArrivalDate = new DateTime(2024, 6, 1), DayNumber = 3, Client = Clients[0], Room = Rooms[0] },
        new Booking { Id = 2, ArrivalDate = new DateTime(2024, 6, 5), DayNumber = 5, Client = Clients[1], Room = Rooms[1] },
        new Booking { Id = 3, ArrivalDate = new DateTime(2024, 6, 10), DayNumber = 2, Client = Clients[2], Room = Rooms[5] },
        new Booking { Id = 4, ArrivalDate = new DateTime(2024, 6, 15), DayNumber = 4, Client = Clients[3], Room = Rooms[4] },
        new Booking { Id = 5, ArrivalDate = new DateTime(2024, 6, 20), DayNumber = 7, Client = Clients[4], Room = Rooms[6] },
        new Booking { Id = 6, ArrivalDate = new DateTime(2024, 6, 25), DayNumber = 3, Client = Clients[5], Room = Rooms[7] },
        new Booking { Id = 7, ArrivalDate = new DateTime(2024, 6, 30), DayNumber = 5, Client = Clients[6], Room = Rooms[9] },
        new Booking { Id = 8, ArrivalDate = new DateTime(2024, 7, 5), DayNumber = 2, Client = Clients[7], Room = Rooms[10] },
        new Booking { Id = 9, ArrivalDate = new DateTime(2024, 7, 10), DayNumber = 4, Client = Clients[8], Room = Rooms[12] },
        new Booking { Id = 10, ArrivalDate = new DateTime(2024, 7, 15), DayNumber = 6, Client = Clients[9], Room = Rooms[13] },
        new Booking { Id = 11, ArrivalDate = new DateTime(2024, 7, 20), DayNumber = 3, Client = Clients[10], Room = Rooms[9] },
        new Booking { Id = 12, ArrivalDate = new DateTime(2024, 7, 25), DayNumber = 4, Client = Clients[11], Room = Rooms[9] },
        new Booking { Id = 13, ArrivalDate = new DateTime(2024, 8, 1), DayNumber = 5, Client = Clients[12], Room = Rooms[9] },
        new Booking { Id = 14, ArrivalDate = new DateTime(2024, 8, 10), DayNumber = 2, Client = Clients[13], Room = Rooms[9] },
        new Booking { Id = 15, ArrivalDate = new DateTime(2024, 7, 22), DayNumber = 3, Client = Clients[14], Room = Rooms[10] },
        new Booking { Id = 16, ArrivalDate = new DateTime(2024, 8, 5), DayNumber = 6, Client = Clients[2], Room = Rooms[10] },
        new Booking { Id = 17, ArrivalDate = new DateTime(2024, 8, 12), DayNumber = 4, Client = Clients[4], Room = Rooms[10] },
        new Booking { Id = 18, ArrivalDate = new DateTime(2024, 8, 15), DayNumber = 7, Client = Clients[5], Room = Rooms[12] },
        new Booking { Id = 19, ArrivalDate = new DateTime(2024, 8, 20), DayNumber = 3, Client = Clients[6], Room = Rooms[12] },
        new Booking { Id = 20, ArrivalDate = new DateTime(2024, 8, 22), DayNumber = 5, Client = Clients[7], Room = Rooms[13] },
        new Booking { Id = 21, ArrivalDate = new DateTime(2024, 8, 25), DayNumber = 4, Client = Clients[8], Room = Rooms[13] },
        new Booking { Id = 22, ArrivalDate = new DateTime(2024, 9, 1), DayNumber = 2, Client = Clients[9], Room = Rooms[11] },
        new Booking { Id = 23, ArrivalDate = new DateTime(2024, 9, 5), DayNumber = 3, Client = Clients[10], Room = Rooms[11] },
        new Booking { Id = 24, ArrivalDate = new DateTime(2024, 9, 10), DayNumber = 4, Client = Clients[11], Room = Rooms[11] }
    ];
}