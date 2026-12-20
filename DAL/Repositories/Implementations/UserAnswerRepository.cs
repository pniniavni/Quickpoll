using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class UserAnswerRepository : Repository<UserAnswer>, IUserAnswerRepository
{
    public UserAnswerRepository(SurveyDbContext context) : base(context) { }
    public override async Task<UserAnswer?> GetByIdAsync(int id) => await Entities.Include(x => x.User).Include(x => x.Option).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<UserAnswer>> GetAllAsync() => await Entities.Include(x => x.User).Include(x => x.Option).ToListAsync();
    public async Task<List<UserAnswer>> GetByUserAsync(int userId) => await Entities.Where(x => x.UserId == userId).ToListAsync();
}
