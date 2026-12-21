using Hotel.Application.Contracts;
using Hotel.Application.Contracts.Clients;
using Hotel.Domain;
using Hotel.Domain.Model;

namespace Hotel.Application.Services;

public class ClientService(IRepository<Client, long> repository) : IApplicationService<ClientDto, ClientCreateUpdateDto, long>
{
    public async Task<ClientDto> Create(ClientCreateUpdateDto dto)
    {
        var clients = await repository.ReadAll();
        var entity = new Client
        {
            Id = clients.Count == 0 ? 1 : clients.Max(x => x.Id) + 1,
            PassportNumber = dto.PassportNumber,
            LastName = dto.LastName,
            FirstName = dto.FirstName,
            Patronymic = dto.Patronymic,
            BirthDate = dto.BirthDate,
            Citizenship = dto.Citizenship
        };
        return Mapper.Map(await repository.Create(entity));
    }

    public Task<bool> Delete(long id) => repository.Delete(id);

    public async Task<ClientDto?> Get(long id)
    {
        var entity = await repository.Read(id);
        return entity is null ? null : Mapper.Map(entity);
    }

    public async Task<IList<ClientDto>> GetAll() => Mapper.Map(await repository.ReadAll());

    public async Task<ClientDto> Update(ClientCreateUpdateDto dto, long id)
    {
        var entity = await repository.Read(id);
        if (entity is null)
            throw new KeyNotFoundException($"Client {id} was not found.");

        entity.PassportNumber = dto.PassportNumber;
        entity.LastName = dto.LastName;
        entity.FirstName = dto.FirstName;
        entity.Patronymic = dto.Patronymic;
        entity.BirthDate = dto.BirthDate;
        entity.Citizenship = dto.Citizenship;
        return Mapper.Map(await repository.Update(entity));
    }
}
