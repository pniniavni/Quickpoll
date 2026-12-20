using DTO;

namespace BLL.Services;

public interface ISurveyAnswerService : IService<SurveyAnswerDto, SurveyAnswerPostDto>
{
    Task<List<SurveyAnswerDto>> GetBySurveyAsync(int surveyId);
}
