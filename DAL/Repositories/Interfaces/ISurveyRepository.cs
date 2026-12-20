namespace DAL.Repositories;

public interface ISurveyRepository : IRepository<Survey>
{
    Task<List<Survey>> GetByCategoryAsync(int categoryId);
    Task<List<Survey>> GetByUserAsync(int userId);
}
