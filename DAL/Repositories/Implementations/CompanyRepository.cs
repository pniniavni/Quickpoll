using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class CompanyRepository : Repository<Company>, ICompanyRepository
{
    public CompanyRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Company?> GetByIdAsync(int id) => await Entities.Include(x => x.Users).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Company>> GetAllAsync() => await Entities.Include(x => x.Users).ToListAsync();
}
