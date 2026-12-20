using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class UserService : Service<User, UserDto, UserPostDto>, IUserService
{
    private readonly IUserRepository UserRepository;
    public UserService(IUserRepository r, IMapper m) : base(r, m) => UserRepository = r;
    public async Task<UserDto?> GetByMailAsync(string mail) { var user = await UserRepository.GetByMailAsync(mail); return user is null ? null : Mapper.Map<UserDto>(user); }
}
