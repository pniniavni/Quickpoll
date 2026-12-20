using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Category?> GetByIdAsync(int id) => await Entities.Include(x => x.Surveys).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Category>> GetAllAsync() => await Entities.Include(x => x.Surveys).ToListAsync();
}
