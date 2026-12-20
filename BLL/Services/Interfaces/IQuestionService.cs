using DTO;

namespace BLL.Services;

public interface IQuestionService : IService<QuestionDto, QuestionPostDto>
{
    Task<List<QuestionDto>> GetBySurveyAsync(int surveyId);
}
