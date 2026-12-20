using DTO;

namespace BLL.Services;

public interface IUserService : IService<UserDto, UserPostDto>
{
    Task<UserDto?> GetByMailAsync(string mail);
}
