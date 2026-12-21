using Hotel.Domain;
using Hotel.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.EFCore;

public class EfCoreRepository<TEntity, TKey>(HotelDbContext context) : IRepository<TEntity, TKey>
    where TEntity : class
{
    private DbSet<TEntity> Set => context.Set<TEntity>();

    public async Task<TEntity> Create(TEntity entity)
    {
        Set.Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<TEntity?> Read(TKey entityId)
    {
        return typeof(TEntity) switch
        {
            var type when type == typeof(RoomType) => await Set.FindAsync(entityId) as TEntity,
            var type when type == typeof(Room) => await Set.AsQueryable().OfType<Room>().Include(x => x.Type).FirstOrDefaultAsync(x => x.Id == (long)(object)entityId!) as TEntity,
            var type when type == typeof(Client) => await Set.FindAsync(entityId) as TEntity,
            var type when type == typeof(Booking) => await Set.AsQueryable().OfType<Booking>().Include(x => x.Client).Include(x => x.Room).ThenInclude(x => x.Type).FirstOrDefaultAsync(x => x.Id == (long)(object)entityId!) as TEntity,
            _ => await Set.FindAsync(entityId)
        };
    }

    public async Task<IList<TEntity>> ReadAll()
    {
        IQueryable<TEntity> query = Set;

        if (typeof(TEntity) == typeof(Room))
            query = query.AsQueryable().OfType<Room>().Include(x => x.Type).Cast<TEntity>();
        else if (typeof(TEntity) == typeof(Booking))
            query = query.AsQueryable().OfType<Booking>().Include(x => x.Client).Include(x => x.Room).ThenInclude(x => x.Type).Cast<TEntity>();

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<TEntity> Update(TEntity entity)
    {
        Set.Update(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Delete(TKey entityId)
    {
        var entity = await Set.FindAsync(entityId);
        if (entity is null)
            return false;

        Set.Remove(entity);
        await context.SaveChangesAsync();
        return true;
    }
}
