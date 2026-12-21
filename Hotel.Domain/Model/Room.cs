namespace Hotel.Domain.Model;

/// <summary>
/// Номер
/// </summary>
public class Room
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public required long Id { get; set; }

    /// <summary>
    /// Номер комнаты
    /// </summary>
    public required long Number { get; set; }

    /// <summary>
    /// Этаж комнаты
    /// </summary>
    public required long Floor { get; set; }

    /// <summary>
    /// Наличие балкона
    /// </summary>
    public required bool HasBalcony { get; set; }

    /// <summary>
    /// Тип комнаты
    /// </summary>
    public required RoomType Type { get; set; }
}