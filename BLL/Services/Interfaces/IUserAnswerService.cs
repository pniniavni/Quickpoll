using DTO;

namespace BLL.Services;

public interface IUserAnswerService : IService<UserAnswerDto, UserAnswerPostDto>
{
    Task<List<UserAnswerDto>> GetByUserAsync(int userId);
}
