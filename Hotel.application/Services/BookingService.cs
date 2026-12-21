using Hotel.Application.Contracts;
using Hotel.Application.Contracts.Bookings;
using Hotel.Domain;
using Hotel.Domain.Model;

namespace Hotel.Application.Services;

public class BookingService(
    IRepository<Booking, long> bookingRepository,
    IRepository<Client, long> clientRepository,
    IRepository<Room, long> roomRepository) : IApplicationService<BookingDto, BookingCreateUpdateDto, long>
{
    public async Task<BookingDto> Create(BookingCreateUpdateDto dto)
    {
        var client = await clientRepository.Read(dto.Client.Id);
        if (client is null)
            throw new KeyNotFoundException($"Client {dto.Client.Id} was not found.");

        var room = await roomRepository.Read(dto.Room.Id);
        if (room is null)
            throw new KeyNotFoundException($"Room {dto.Room.Id} was not found.");

        var bookings = await bookingRepository.ReadAll();
        var entity = new Booking
        {
            Id = bookings.Count == 0 ? 1 : bookings.Max(x => x.Id) + 1,
            ArrivalDate = dto.ArrivalDate,
            DayNumber = dto.DayNumber,
            Client = client,
            Room = room
        };
        return Mapper.Map(await bookingRepository.Create(entity));
    }

    public Task<bool> Delete(long id) => bookingRepository.Delete(id);

    public async Task<BookingDto?> Get(long id)
    {
        var booking = await bookingRepository.Read(id);
        return booking is null ? null : Mapper.Map(booking);
    }

    public async Task<IList<BookingDto>> GetAll() => Mapper.Map(await bookingRepository.ReadAll());

    public async Task<BookingDto> Update(BookingCreateUpdateDto dto, long id)
    {
        var booking = await bookingRepository.Read(id);
        if (booking is null)
            throw new KeyNotFoundException($"Booking {id} was not found.");

        var client = await clientRepository.Read(dto.Client.Id);
        if (client is null)
            throw new KeyNotFoundException($"Client {dto.Client.Id} was not found.");

        var room = await roomRepository.Read(dto.Room.Id);
        if (room is null)
            throw new KeyNotFoundException($"Room {dto.Room.Id} was not found.");

        booking.ArrivalDate = dto.ArrivalDate;
        booking.DayNumber = dto.DayNumber;
        booking.Client = client;
        booking.Room = room;
        return Mapper.Map(await bookingRepository.Update(booking));
    }
}
