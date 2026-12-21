using Hotel.Application.Contracts;
using Hotel.Application.Contracts.Rooms;
using Hotel.Domain;
using Hotel.Domain.Model;

namespace Hotel.Application.Services;

public class RoomService(IRepository<Room, long> roomRepository, IRepository<RoomType, long> roomTypeRepository) : IApplicationService<RoomDto, RoomCreateUpdateDto, long>
{
    public async Task<RoomDto> Create(RoomCreateUpdateDto dto)
    {
        var type = await roomTypeRepository.Read(dto.Type.Id);
        if (type is null)
            throw new KeyNotFoundException($"Room type {dto.Type.Id} was not found.");

        var rooms = await roomRepository.ReadAll();
        var entity = new Room
        {
            Id = rooms.Count == 0 ? 1 : rooms.Max(x => x.Id) + 1,
            Number = dto.Number,
            Floor = dto.Floor,
            HasBalcony = dto.HasBalcony,
            Type = type
        };
        return Mapper.Map(await roomRepository.Create(entity));
    }

    public Task<bool> Delete(long id) => roomRepository.Delete(id);

    public async Task<RoomDto?> Get(long id)
    {
        var entity = await roomRepository.Read(id);
        return entity is null ? null : Mapper.Map(entity);
    }

    public async Task<IList<RoomDto>> GetAll() => Mapper.Map(await roomRepository.ReadAll());

    public async Task<RoomDto> Update(RoomCreateUpdateDto dto, long id)
    {
        var entity = await roomRepository.Read(id);
        if (entity is null)
            throw new KeyNotFoundException($"Room {id} was not found.");

        var type = await roomTypeRepository.Read(dto.Type.Id);
        if (type is null)
            throw new KeyNotFoundException($"Room type {dto.Type.Id} was not found.");

        entity.Number = dto.Number;
        entity.Floor = dto.Floor;
        entity.HasBalcony = dto.HasBalcony;
        entity.Type = type;
        return Mapper.Map(await roomRepository.Update(entity));
    }
}
