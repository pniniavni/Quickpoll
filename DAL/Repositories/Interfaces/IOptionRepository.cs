namespace DAL.Repositories;

public interface IOptionRepository : IRepository<Option>
{
    Task<List<Option>> GetByQuestionAsync(int questionId);
}
