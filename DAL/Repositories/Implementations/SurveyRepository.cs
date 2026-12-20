using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class SurveyRepository : Repository<Survey>, ISurveyRepository
{
    public SurveyRepository(SurveyDbContext context) : base(context) { }
    private IQueryable<Survey> WithRelations() => Entities.Include(x => x.Coupon).Include(x => x.User).Include(x => x.Category).Include(x => x.Questions);
    public override async Task<Survey?> GetByIdAsync(int id) => await WithRelations().FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Survey>> GetAllAsync() => await WithRelations().ToListAsync();
    public async Task<List<Survey>> GetByCategoryAsync(int categoryId) => await WithRelations().Where(x => x.CategoryId == categoryId).ToListAsync();
    public async Task<List<Survey>> GetByUserAsync(int userId) => await WithRelations().Where(x => x.UserId == userId).ToListAsync();
}
