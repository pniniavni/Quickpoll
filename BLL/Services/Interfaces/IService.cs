namespace BLL.Services;

public interface IService<TDto, TPostDto>
{
    Task<TDto?> GetByIdAsync(int id);
    Task<List<TDto>> GetAllAsync();
    Task<TDto> AddAsync(TPostDto dto);
    Task<TDto?> UpdateAsync(int id, TPostDto dto);
    Task<bool> DeleteAsync(int id);
}
