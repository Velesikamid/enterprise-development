using Hotel.Application.Contracts;
using Hotel.Application.Contracts.RoomTypes;
using Hotel.Domain;
using Hotel.Domain.Model;

namespace Hotel.Application.Services;

public class RoomTypeService(IRepository<RoomType, long> repository) : IApplicationService<RoomTypeDto, RoomTypeCreateUpdateDto, long>
{
    public async Task<RoomTypeDto> Create(RoomTypeCreateUpdateDto dto)
    {
        var entities = await repository.ReadAll();
        var entity = new RoomType
        {
            Id = entities.Count == 0 ? 1 : entities.Max(x => x.Id) + 1,
            Category = dto.Category,
            Square = dto.Square,
            BedNumber = dto.BedNumber,
            HasBathroom = dto.HasBathroom,
            Price = dto.Price
        };
        return Mapper.Map(await repository.Create(entity));
    }

    public Task<bool> Delete(long id) => repository.Delete(id);

    public async Task<RoomTypeDto?> Get(long id)
    {
        var entity = await repository.Read(id);
        return entity is null ? null : Mapper.Map(entity);
    }

    public async Task<IList<RoomTypeDto>> GetAll() => Mapper.Map(await repository.ReadAll());

    public async Task<RoomTypeDto> Update(RoomTypeCreateUpdateDto dto, long id)
    {
        var entity = await repository.Read(id);
        if (entity is null)
            throw new KeyNotFoundException($"Room type {id} was not found.");

        entity.Category = dto.Category;
        entity.Square = dto.Square;
        entity.BedNumber = dto.BedNumber;
        entity.HasBathroom = dto.HasBathroom;
        entity.Price = dto.Price;
        return Mapper.Map(await repository.Update(entity));
    }
}
