using DTO;

namespace BLL.Services;

public interface ISurveyService : IService<SurveyDto, SurveyPostDto>
{
    Task<List<SurveyDto>> GetByCategoryAsync(int categoryId);
    Task<List<SurveyDto>> GetByUserAsync(int userId);
}
