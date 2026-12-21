using Hotel.Application.Contracts.Bookings;
using Hotel.Application.Contracts.Clients;
using Hotel.Application.Contracts.Rooms;
using Hotel.Application.Contracts.RoomTypes;
using Hotel.Domain.Model;

namespace Hotel.Application;

public static class Mapper
{
    public static BookingDto Map(Booking entity) => new(entity.Id, entity.ArrivalDate, entity.DayNumber, Map(entity.Client), Map(entity.Room));

    public static ClientDto Map(Client entity) => new(entity.Id, entity.PassportNumber, entity.LastName, entity.FirstName, entity.Patronymic, entity.BirthDate, entity.Citizenship);

    public static RoomDto Map(Room entity) => new(entity.Id, entity.Number, entity.Floor, entity.HasBalcony, Map(entity.Type));

    public static RoomTypeDto Map(RoomType entity) => new(entity.Id, entity.Category, entity.Square, entity.BedNumber, entity.HasBathroom, entity.Price);

    public static IList<BookingDto> Map(IList<Booking> entities) => [.. entities.Select(Map)];

    public static IList<ClientDto> Map(IList<Client> entities) => [.. entities.Select(Map)];

    public static IList<RoomDto> Map(IList<Room> entities) => [.. entities.Select(Map)];

    public static IList<RoomTypeDto> Map(IList<RoomType> entities) => [.. entities.Select(Map)];
}
