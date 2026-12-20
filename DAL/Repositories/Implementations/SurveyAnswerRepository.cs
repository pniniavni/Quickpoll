using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class SurveyAnswerRepository : Repository<SurveyAnswer>, ISurveyAnswerRepository
{
    public SurveyAnswerRepository(SurveyDbContext context) : base(context) { }
    public override async Task<SurveyAnswer?> GetByIdAsync(int id) => await Entities.Include(x => x.Survey).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<SurveyAnswer>> GetAllAsync() => await Entities.Include(x => x.Survey).ToListAsync();
    public async Task<List<SurveyAnswer>> GetBySurveyAsync(int surveyId) => await Entities.Where(x => x.SurveyId == surveyId).ToListAsync();
}
