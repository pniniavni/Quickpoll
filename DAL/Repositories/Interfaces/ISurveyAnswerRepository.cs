namespace DAL.Repositories;

public interface ISurveyAnswerRepository : IRepository<SurveyAnswer>
{
    Task<List<SurveyAnswer>> GetBySurveyAsync(int surveyId);
}
