using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(SurveyDbContext context) : base(context) { }
    public override async Task<User?> GetByIdAsync(int id) => await Entities.Include(x => x.Company).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<User>> GetAllAsync() => await Entities.Include(x => x.Company).ToListAsync();
    public async Task<User?> GetByMailAsync(string mail) => await Entities.Include(x => x.Company).FirstOrDefaultAsync(x => x.Mail == mail);
}
