using Hotel.Application.Contracts;
using Hotel.Domain;
using Hotel.Domain.Model;

namespace Hotel.Application.Services;

public class HotelAnalyticsService(
    IRepository<Booking, long> bookingRepository,
    IRepository<Room, long> roomRepository)
{
    public async Task<IList<ClientNameDto>> GetClientsByRoomType(long roomTypeId)
    {
        var bookings = await bookingRepository.ReadAll();
        return [.. bookings
            .Where(x => x.Room.Type.Id == roomTypeId)
            .Select(x => x.Client)
            .DistinctBy(x => x.Id)
            .OrderBy(x => x.LastName, StringComparer.InvariantCulture)
            .ThenBy(x => x.FirstName, StringComparer.InvariantCulture)
            .ThenBy(x => x.Patronymic, StringComparer.InvariantCulture)
            .Select(x => new ClientNameDto(x.LastName, x.FirstName, x.Patronymic))];
    }

    public async Task<IList<RoomNumberDto>> GetBookedRooms(DateTime date)
    {
        var bookings = await bookingRepository.ReadAll();
        return [.. bookings
            .Where(x => x.ArrivalDate <= date && x.ArrivalDate.AddDays(x.DayNumber) >= date)
            .Select(x => x.Room.Number)
            .Distinct()
            .OrderBy(x => x)
            .Select(x => new RoomNumberDto(x))];
    }

    public async Task<IList<RoomNumberDto>> GetTopBookedRooms(int count = 5)
    {
        var bookings = await bookingRepository.ReadAll();
        return [.. bookings
            .GroupBy(x => x.Room.Number)
            .OrderByDescending(x => x.Count())
            .ThenBy(x => x.Key)
            .Take(count)
            .Select(x => new RoomNumberDto(x.Key))];
    }

    public async Task<IList<RoomBookingCountDto>> GetBookingCounts()
    {
        var rooms = await roomRepository.ReadAll();
        var bookings = await bookingRepository.ReadAll();
        return [.. rooms
            .OrderBy(x => x.Number)
            .Select(x => new RoomBookingCountDto(x.Id, x.Number, bookings.Count(b => b.Room.Id == x.Id)))];
    }

    public async Task<IList<ClientNameDto>> GetTopClients(int count = 5)
    {
        var bookings = await bookingRepository.ReadAll();
        return [.. bookings
            .GroupBy(x => x.Client)
            .OrderByDescending(x => x.Sum(b => b.DayNumber * b.Room.Type.Price))
            .ThenBy(x => x.Key.LastName, StringComparer.InvariantCulture)
            .ThenBy(x => x.Key.FirstName, StringComparer.InvariantCulture)
            .ThenBy(x => x.Key.Patronymic, StringComparer.InvariantCulture)
            .Take(count)
            .Select(x => new ClientNameDto(x.Key.LastName, x.Key.FirstName, x.Key.Patronymic))];
    }
}
