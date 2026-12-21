namespace Hotel.Application.Contracts.Clients;

/// <summary>
/// DTO для GET-запросов к клиентам
/// </summary>
/// <param name="Id">Идентификатор</param>
/// <param name="PassportNumber">Номер паспорта</param>
/// <param name="LastName">Фамилия</param>
/// <param name="FirstName">Имя</param>
/// <param name="Patronymic">Отчество</param>
/// <param name="BirthDate">Дата рождения</param>
/// <param name="Citizenship">Гражданство</param>
public record ClientDto(long Id, string PassportNumber, string LastName, string FirstName, string? Patronymic, DateTime BirthDate, string Citizenship);