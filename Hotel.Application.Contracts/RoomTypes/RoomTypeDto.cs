using Hotel.Shared;

namespace Hotel.Application.Contracts.RoomTypes;

/// <summary>
/// DTO для GET-запросов к типам комнат
/// </summary>
/// <param name="Id">Идентификатор</param>
/// <param name="Category">Категория номера</param>
/// <param name="Square">Площадь</param>
/// <param name="BedNumber">Количество кроватей</param>
/// <param name="HasBathroom">Наличие ванны/душа</param>
/// <param name="Price">Цена комнаты за сутки проживания</param>
public record RoomTypeDto(long Id, RoomCategory Category, decimal Square, long BedNumber, bool HasBathroom, decimal Price);
