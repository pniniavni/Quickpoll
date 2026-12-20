using AutoMapper;
using DAL.Repositories;

namespace BLL.Services;

public abstract class Service<TEntity, TDto, TPostDto> : IService<TDto, TPostDto> where TEntity : class
{
    protected readonly IRepository<TEntity> Repository;
    protected readonly IMapper Mapper;
    protected Service(IRepository<TEntity> repository, IMapper mapper) { Repository = repository; Mapper = mapper; }
    public virtual async Task<TDto?> GetByIdAsync(int id) { var entity = await Repository.GetByIdAsync(id); return entity is null ? default : Mapper.Map<TDto>(entity); }
    public virtual async Task<List<TDto>> GetAllAsync() => Mapper.Map<List<TDto>>(await Repository.GetAllAsync());
    public virtual async Task<TDto> AddAsync(TPostDto dto) { var saved = await Repository.AddAsync(Mapper.Map<TEntity>(dto)); return Mapper.Map<TDto>(await Repository.GetByIdAsync((int)saved.GetType().GetProperty("Id")!.GetValue(saved)!)); }
    public virtual async Task<TDto?> UpdateAsync(int id, TPostDto dto) { var entity = Mapper.Map<TEntity>(dto); entity.GetType().GetProperty("Id")!.SetValue(entity, id); var updated = await Repository.UpdateAsync(entity); return updated is null ? default : Mapper.Map<TDto>(updated); }
    public virtual Task<bool> DeleteAsync(int id) => Repository.DeleteAsync(id);
}
