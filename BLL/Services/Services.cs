using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public interface IService<TDto, TPostDto>
{
    Task<TDto?> GetByIdAsync(int id);
    Task<List<TDto>> GetAllAsync();
    Task<TDto> AddAsync(TPostDto dto);
    Task<TDto?> UpdateAsync(int id, TPostDto dto);
    Task<bool> DeleteAsync(int id);
}

public abstract class Service<TEntity, TDto, TPostDto> : IService<TDto, TPostDto> where TEntity : class
{
    protected readonly IRepository<TEntity> Repository;
    protected readonly IMapper Mapper;
    protected Service(IRepository<TEntity> repository, IMapper mapper) { Repository = repository; Mapper = mapper; }
    public virtual async Task<TDto?> GetByIdAsync(int id) { var entity = await Repository.GetByIdAsync(id); return entity is null ? default : Mapper.Map<TDto>(entity); }
    public virtual async Task<List<TDto>> GetAllAsync() => Mapper.Map<List<TDto>>(await Repository.GetAllAsync());
    public virtual async Task<TDto> AddAsync(TPostDto dto) { var saved = await Repository.AddAsync(Mapper.Map<TEntity>(dto)); return Mapper.Map<TDto>(await Repository.GetByIdAsync((int)saved.GetType().GetProperty("Id")!.GetValue(saved)!)); }
    public virtual async Task<TDto?> UpdateAsync(int id, TPostDto dto) { var entity = Mapper.Map<TEntity>(dto); entity.GetType().GetProperty("Id")!.SetValue(entity, id); var updated = await Repository.UpdateAsync(entity); return updated is null ? default : Mapper.Map<TDto>(updated); }
    public virtual Task<bool> DeleteAsync(int id) => Repository.DeleteAsync(id);
}

public interface ICompanyService : IService<CompanyDto, CompanyPostDto> { }
public interface ICouponService : IService<CouponDto, CouponPostDto> { }
public interface ICategoryService : IService<CategoryDto, CategoryPostDto> { }
public interface IUserService : IService<UserDto, UserPostDto>
{
    Task<UserDto?> GetByMailAsync(string mail);
}
public interface ISurveyService : IService<SurveyDto, SurveyPostDto>
{
    Task<List<SurveyDto>> GetByCategoryAsync(int categoryId);
    Task<List<SurveyDto>> GetByUserAsync(int userId);
}
public interface IQuestionService : IService<QuestionDto, QuestionPostDto>
{
    Task<List<QuestionDto>> GetBySurveyAsync(int surveyId);
}
public interface IOptionService : IService<OptionDto, OptionPostDto>
{
    Task<List<OptionDto>> GetByQuestionAsync(int questionId);
}
public interface ISurveyAnswerService : IService<SurveyAnswerDto, SurveyAnswerPostDto>
{
    Task<List<SurveyAnswerDto>> GetBySurveyAsync(int surveyId);
}
public interface IUserAnswerService : IService<UserAnswerDto, UserAnswerPostDto>
{
    Task<List<UserAnswerDto>> GetByUserAsync(int userId);
}

public class CompanyService : Service<Company, CompanyDto, CompanyPostDto>, ICompanyService { public CompanyService(ICompanyRepository r, IMapper m) : base(r, m) { } }
public class CouponService : Service<Coupon, CouponDto, CouponPostDto>, ICouponService { public CouponService(ICouponRepository r, IMapper m) : base(r, m) { } }
public class CategoryService : Service<Category, CategoryDto, CategoryPostDto>, ICategoryService { public CategoryService(ICategoryRepository r, IMapper m) : base(r, m) { } }

public class UserService : Service<User, UserDto, UserPostDto>, IUserService
{
    private readonly IUserRepository UserRepository;
    public UserService(IUserRepository r, IMapper m) : base(r, m) => UserRepository = r;
    public async Task<UserDto?> GetByMailAsync(string mail) { var user = await UserRepository.GetByMailAsync(mail); return user is null ? null : Mapper.Map<UserDto>(user); }
}

public class SurveyService : Service<Survey, SurveyDto, SurveyPostDto>, ISurveyService
{
    private readonly ISurveyRepository SurveyRepository;
    public SurveyService(ISurveyRepository r, IMapper m) : base(r, m) => SurveyRepository = r;
    public async Task<List<SurveyDto>> GetByCategoryAsync(int id) => Mapper.Map<List<SurveyDto>>(await SurveyRepository.GetByCategoryAsync(id));
    public async Task<List<SurveyDto>> GetByUserAsync(int id) => Mapper.Map<List<SurveyDto>>(await SurveyRepository.GetByUserAsync(id));
}

public class QuestionService : Service<Question, QuestionDto, QuestionPostDto>, IQuestionService
{
    private readonly IQuestionRepository QuestionRepository;
    public QuestionService(IQuestionRepository r, IMapper m) : base(r, m) => QuestionRepository = r;
    public async Task<List<QuestionDto>> GetBySurveyAsync(int id) => Mapper.Map<List<QuestionDto>>(await QuestionRepository.GetBySurveyAsync(id));
}

public class OptionService : Service<Option, OptionDto, OptionPostDto>, IOptionService
{
    private readonly IOptionRepository OptionRepository;
    public OptionService(IOptionRepository r, IMapper m) : base(r, m) => OptionRepository = r;
    public async Task<List<OptionDto>> GetByQuestionAsync(int id) => Mapper.Map<List<OptionDto>>(await OptionRepository.GetByQuestionAsync(id));
}

public class SurveyAnswerService : Service<SurveyAnswer, SurveyAnswerDto, SurveyAnswerPostDto>, ISurveyAnswerService
{
    private readonly ISurveyAnswerRepository AnswerRepository;
    public SurveyAnswerService(ISurveyAnswerRepository r, IMapper m) : base(r, m) => AnswerRepository = r;
    public async Task<List<SurveyAnswerDto>> GetBySurveyAsync(int id) => Mapper.Map<List<SurveyAnswerDto>>(await AnswerRepository.GetBySurveyAsync(id));
}

public class UserAnswerService : Service<UserAnswer, UserAnswerDto, UserAnswerPostDto>, IUserAnswerService
{
    private readonly IUserAnswerRepository AnswerRepository;
    public UserAnswerService(IUserAnswerRepository r, IMapper m) : base(r, m) => AnswerRepository = r;
    public async Task<List<UserAnswerDto>> GetByUserAsync(int id) => Mapper.Map<List<UserAnswerDto>>(await AnswerRepository.GetByUserAsync(id));
}