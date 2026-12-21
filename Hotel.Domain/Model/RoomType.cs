using Hotel.Shared;

namespace Hotel.Domain.Model;

/// <summary>
/// Тип номера
/// </summary>
public class RoomType
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public required long Id { get; set; }

    /// <summary>
    /// Категория номера
    /// </summary>
    public required RoomCategory Category { get; set; }

    /// <summary>
    /// Площадь
    /// </summary>
    public required decimal Square { get; set; }

    /// <summary>
    /// Количество кроватей
    /// </summary>
    public required long BedNumber { get; set; }

    /// <summary>
    /// Наличие ванны/душа
    /// </summary>
    public required bool HasBathroom { get; set; }

    /// <summary>
    /// Цена комнаты за сутки проживания
    /// </summary>
    public required decimal Price { get; set; }
}