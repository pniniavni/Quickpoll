using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id);
    Task<List<TEntity>> GetAllAsync();
    Task<TEntity> AddAsync(TEntity entity);
    Task<TEntity?> UpdateAsync(TEntity entity);
    Task<bool> DeleteAsync(int id);
}

public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly SurveyDbContext Context;
    protected DbSet<TEntity> Entities => Context.Set<TEntity>();

    protected Repository(SurveyDbContext context) => Context = context;

    public virtual async Task<TEntity?> GetByIdAsync(int id) => await Entities.FindAsync(id);

    public virtual async Task<List<TEntity>> GetAllAsync() => await Entities.ToListAsync();

    public virtual async Task<TEntity> AddAsync(TEntity entity)
    {
        Entities.Add(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task<TEntity?> UpdateAsync(TEntity entity)
    {
        var id = (int)(entity.GetType().GetProperty("Id")?.GetValue(entity) ?? 0);
        var existing = await Entities.FindAsync(id);
        if (existing is null) return null;
        Context.Entry(existing).CurrentValues.SetValues(entity);
        await Context.SaveChangesAsync();
        return existing;
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var existing = await Entities.FindAsync(id);
        if (existing is null) return false;
        Entities.Remove(existing);
        await Context.SaveChangesAsync();
        return true;
    }
}

public interface ICompanyRepository : IRepository<Company> { }
public interface ICouponRepository : IRepository<Coupon> { }
public interface ICategoryRepository : IRepository<Category> { }
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByMailAsync(string mail);
}
public interface ISurveyRepository : IRepository<Survey>
{
    Task<List<Survey>> GetByCategoryAsync(int categoryId);
    Task<List<Survey>> GetByUserAsync(int userId);
}
public interface IQuestionRepository : IRepository<Question>
{
    Task<List<Question>> GetBySurveyAsync(int surveyId);
}
public interface IOptionRepository : IRepository<Option>
{
    Task<List<Option>> GetByQuestionAsync(int questionId);
}
public interface ISurveyAnswerRepository : IRepository<SurveyAnswer>
{
    Task<List<SurveyAnswer>> GetBySurveyAsync(int surveyId);
}
public interface IUserAnswerRepository : IRepository<UserAnswer>
{
    Task<List<UserAnswer>> GetByUserAsync(int userId);
}

public class CompanyRepository : Repository<Company>, ICompanyRepository
{
    public CompanyRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Company?> GetByIdAsync(int id) => await Entities.Include(x => x.Users).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Company>> GetAllAsync() => await Entities.Include(x => x.Users).ToListAsync();
}

public class CouponRepository : Repository<Coupon>, ICouponRepository
{
    public CouponRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Coupon?> GetByIdAsync(int id) => await Entities.Include(x => x.Surveys).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Coupon>> GetAllAsync() => await Entities.Include(x => x.Surveys).ToListAsync();
}

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Category?> GetByIdAsync(int id) => await Entities.Include(x => x.Surveys).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Category>> GetAllAsync() => await Entities.Include(x => x.Surveys).ToListAsync();
}

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(SurveyDbContext context) : base(context) { }
    public override async Task<User?> GetByIdAsync(int id) => await Entities.Include(x => x.Company).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<User>> GetAllAsync() => await Entities.Include(x => x.Company).ToListAsync();
    public async Task<User?> GetByMailAsync(string mail) => await Entities.Include(x => x.Company).FirstOrDefaultAsync(x => x.Mail == mail);
}

public class SurveyRepository : Repository<Survey>, ISurveyRepository
{
    public SurveyRepository(SurveyDbContext context) : base(context) { }
    private IQueryable<Survey> WithRelations() => Entities.Include(x => x.Coupon).Include(x => x.User).Include(x => x.Category).Include(x => x.Questions);
    public override async Task<Survey?> GetByIdAsync(int id) => await WithRelations().FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Survey>> GetAllAsync() => await WithRelations().ToListAsync();
    public async Task<List<Survey>> GetByCategoryAsync(int categoryId) => await WithRelations().Where(x => x.CategoryId == categoryId).ToListAsync();
    public async Task<List<Survey>> GetByUserAsync(int userId) => await WithRelations().Where(x => x.UserId == userId).ToListAsync();
}

public class QuestionRepository : Repository<Question>, IQuestionRepository
{
    public QuestionRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Question?> GetByIdAsync(int id) => await Entities.Include(x => x.Options).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Question>> GetAllAsync() => await Entities.Include(x => x.Options).ToListAsync();
    public async Task<List<Question>> GetBySurveyAsync(int surveyId) => await Entities.Include(x => x.Options).Where(x => x.SurveyId == surveyId).ToListAsync();
}

public class OptionRepository : Repository<Option>, IOptionRepository
{
    public OptionRepository(SurveyDbContext context) : base(context) { }
    public override async Task<Option?> GetByIdAsync(int id) => await Entities.Include(x => x.Question).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<Option>> GetAllAsync() => await Entities.Include(x => x.Question).ToListAsync();
    public async Task<List<Option>> GetByQuestionAsync(int questionId) => await Entities.Where(x => x.QuestionId == questionId).ToListAsync();
}

public class SurveyAnswerRepository : Repository<SurveyAnswer>, ISurveyAnswerRepository
{
    public SurveyAnswerRepository(SurveyDbContext context) : base(context) { }
    public override async Task<SurveyAnswer?> GetByIdAsync(int id) => await Entities.Include(x => x.Survey).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<SurveyAnswer>> GetAllAsync() => await Entities.Include(x => x.Survey).ToListAsync();
    public async Task<List<SurveyAnswer>> GetBySurveyAsync(int surveyId) => await Entities.Where(x => x.SurveyId == surveyId).ToListAsync();
}

public class UserAnswerRepository : Repository<UserAnswer>, IUserAnswerRepository
{
    public UserAnswerRepository(SurveyDbContext context) : base(context) { }
    public override async Task<UserAnswer?> GetByIdAsync(int id) => await Entities.Include(x => x.User).Include(x => x.Option).FirstOrDefaultAsync(x => x.Id == id);
    public override async Task<List<UserAnswer>> GetAllAsync() => await Entities.Include(x => x.User).Include(x => x.Option).ToListAsync();
    public async Task<List<UserAnswer>> GetByUserAsync(int userId) => await Entities.Where(x => x.UserId == userId).ToListAsync();
}