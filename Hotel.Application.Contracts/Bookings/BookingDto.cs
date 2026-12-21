using Hotel.Application.Contracts.Clients;
using Hotel.Application.Contracts.Rooms;

namespace Hotel.Application.Contracts.Bookings;

/// <summary>
/// DTO для GET-запросов к бронированиям
/// </summary>
/// <param name="Id">Идентификатор</param>
/// <param name="ArrivalDate">Дата заезда</param>
/// <param name="DayNumber">Количество суток проживания</param>
/// <param name="Client">Клиент</param>
/// <param name="Room">Номер</param>
public record BookingDto(long Id, DateTime ArrivalDate, long DayNumber, ClientDto Client, RoomDto Room);