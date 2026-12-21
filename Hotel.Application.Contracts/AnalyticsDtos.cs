using Hotel.Application.Contracts.Clients;

namespace Hotel.Application.Contracts;

public record RoomNumberDto(long Number);

public record RoomBookingCountDto(long RoomId, long RoomNumber, int Count);

public record ClientNameDto(string LastName, string FirstName, string? Patronymic);
