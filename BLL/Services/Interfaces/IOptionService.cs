using DTO;

namespace BLL.Services;

public interface IOptionService : IService<OptionDto, OptionPostDto>
{
    Task<List<OptionDto>> GetByQuestionAsync(int questionId);
}
