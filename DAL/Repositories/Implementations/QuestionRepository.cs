using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class QuestionRepository : Repository<Question>, IQuestionRepository
{
    public QuestionRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Question?> GetByIdAsync(int id) => await Entities.Include(x => x.Options).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Question>> GetAllAsync() => await Entities.Include(x => x.Options).ToListAsync();
    public async Task<List<Question>> GetBySurveyAsync(int surveyId) => await Entities.Include(x => x.Options).Where(x => x.SurveyId == surveyId).ToListAsync();
}
