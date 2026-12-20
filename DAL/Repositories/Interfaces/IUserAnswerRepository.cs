namespace DAL.Repositories;

public interface IUserAnswerRepository : IRepository<UserAnswer>
{
    Task<List<UserAnswer>> GetByUserAsync(int userId);
}
