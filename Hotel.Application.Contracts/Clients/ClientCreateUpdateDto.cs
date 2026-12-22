using System.ComponentModel.DataAnnotations;

namespace Hotel.Application.Contracts.Clients;

/// <summary>
/// DTO для POST/PUT-запросов к клиентам
/// </summary>
/// <param name="PassportNumber">Номер паспорта</param>
/// <param name="LastName">Фамилия</param>
/// <param name="FirstName">Имя</param>
/// <param name="Patronymic">Отчество</param>
/// <param name="BirthDate">Дата рождения</param>
/// <param name="Citizenship">Гражданство</param>
public record ClientCreateUpdateDto(
    [property: Required, MaxLength(32)] string PassportNumber,
    [property: Required, MaxLength(100)] string LastName,
    [property: Required, MaxLength(100)] string FirstName,
    [property: MaxLength(100)] string? Patronymic,
    DateTime BirthDate,
    [property: Required, MaxLength(100)] string Citizenship);
