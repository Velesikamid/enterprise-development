namespace Hotel.Domain.Model;

/// <summary>
/// Бронирование номера
/// </summary>
public class Booking
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public required long Id { get; set; }

    /// <summary>
    /// Дата заезда
    /// </summary>
    public required DateTime ArrivalDate { get; set; }

    /// <summary>
    /// Количество суток проживания
    /// </summary>
    public required long DayNumber { get; set; }

    /// <summary>
    /// Клиент
    /// </summary>
    public required Client Client { get; set; }

    /// <summary>
    /// Номер
    /// </summary>
    public required Room Room { get; set; }
}