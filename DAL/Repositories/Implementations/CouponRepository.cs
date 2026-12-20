using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class CouponRepository : Repository<Coupon>, ICouponRepository
{
    public CouponRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Coupon?> GetByIdAsync(int id) => await Entities.Include(x => x.Surveys).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Coupon>> GetAllAsync() => await Entities.Include(x => x.Surveys).ToListAsync();
}
