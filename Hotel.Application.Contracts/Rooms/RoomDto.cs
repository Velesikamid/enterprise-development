using Hotel.Application.Contracts.RoomTypes;

namespace Hotel.Application.Contracts.Rooms;

/// <summary>
/// DTO для GET-запросов к комнатам
/// </summary>
/// <param name="Id">Идентификатор</param>
/// <param name="Number">Номер комнаты</param>
/// <param name="Floor">Этаж комнаты</param>
/// <param name="HasBalcony">Наличие балкона</param>
/// <param name="Type">Тип комнаты</param>
public record RoomDto(long Id, long Number, long Floor, bool HasBalcony, RoomTypeDto Type);