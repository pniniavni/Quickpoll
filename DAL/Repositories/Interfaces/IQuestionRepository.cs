namespace DAL.Repositories;

public interface IQuestionRepository : IRepository<Question>
{
    Task<List<Question>> GetBySurveyAsync(int surveyId);
}
