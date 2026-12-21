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
public record ClientCreateUpdateDto(string PassportNumber, string LastName, string FirstName, string? Patronymic, DateTime BirthDate, string Citizenship);