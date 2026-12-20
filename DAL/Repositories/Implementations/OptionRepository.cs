using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class OptionRepository : Repository<Option>, IOptionRepository
{
    public OptionRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Option?> GetByIdAsync(int id) => await Entities.Include(x => x.Question).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Option>> GetAllAsync() => await Entities.Include(x => x.Question).ToListAsync();
    public async Task<List<Option>> GetByQuestionAsync(int questionId) => await Entities.Where(x => x.QuestionId == questionId).ToListAsync();
}
