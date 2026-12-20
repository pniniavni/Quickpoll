using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class UserAnswerService : Service<UserAnswer, UserAnswerDto, UserAnswerPostDto>, IUserAnswerService
{
    private readonly IUserAnswerRepository AnswerRepository;
    public UserAnswerService(IUserAnswerRepository r, IMapper m) : base(r, m) => AnswerRepository = r;
    public async Task<List<UserAnswerDto>> GetByUserAsync(int id) => Mapper.Map<List<UserAnswerDto>>(await AnswerRepository.GetByUserAsync(id));
}
