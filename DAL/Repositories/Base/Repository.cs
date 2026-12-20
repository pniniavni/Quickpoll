using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly SurveyDbContext Context;
    protected DbSet<TEntity> Entities => Context.Set<TEntity>();

    protected Repository(SurveyDbContext context) => Context = context;

    public virtual async Task<TEntity?> GetByIdAsync(int id) => await Entities.FindAsync(id);

    public virtual async Task<List<TEntity>> GetAllAsync() => await Entities.ToListAsync();

    public virtual async Task<TEntity> AddAsync(TEntity entity)
    {
        Entities.Add(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task<TEntity?> UpdateAsync(TEntity entity)
    {
        var id = (int)(entity.GetType().GetProperty("Id")?.GetValue(entity) ?? 0);
        var existing = await Entities.FindAsync(id);
        if (existing is null) return null;
        Context.Entry(existing).CurrentValues.SetValues(entity);
        await Context.SaveChangesAsync();
        return existing;
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var existing = await Entities.FindAsync(id);
        if (existing is null) return false;
        Entities.Remove(existing);
        await Context.SaveChangesAsync();
        return true;
    }
}
