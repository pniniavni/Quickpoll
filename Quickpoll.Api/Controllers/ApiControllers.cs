using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[ApiController]
public abstract class CrudController<TDto, TPostDto> : ControllerBase
{
    protected readonly IService<TDto, TPostDto> Service;

    protected CrudController(IService<TDto, TPostDto> service)
    {
        Service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<TDto>>> GetAll() => Ok(await Service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<TDto>> GetById(int id)
    {
        var result = await Service.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<TDto>> Add(TPostDto dto) => Ok(await Service.AddAsync(dto));

    [HttpPut("{id}")]
    public async Task<ActionResult<TDto>> Update(int id, TPostDto dto)
    {
        var result = await Service.UpdateAsync(id, dto);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await Service.DeleteAsync(id) ? NoContent() : NotFound();
}

[Route("api/[controller]")]
public class CompanyController : CrudController<CompanyDto, CompanyPostDto>
{
    public CompanyController(ICompanyService s) : base(s) { }
}

[Route("api/[controller]")]
public class CouponController : CrudController<CouponDto, CouponPostDto>
{
    public CouponController(ICouponService s) : base(s) { }
}

[Route("api/[controller]")]
public class CategoryController : CrudController<CategoryDto, CategoryPostDto>
{
    public CategoryController(ICategoryService s) : base(s) { }
}

[Route("api/[controller]")]
public class UserController : CrudController<UserDto, UserPostDto>
{
    private readonly IUserService _service;
    public UserController(IUserService s) : base(s) { _service = s; }

    [HttpGet("bymail/{mail}")]
    public async Task<ActionResult<UserDto>> GetByMail(string mail)
    {
        var result = await _service.GetByMailAsync(mail);
        return result is null ? NotFound() : Ok(result);
    }
}

[Route("api/[controller]")]
public class SurveyController : CrudController<SurveyDto, SurveyPostDto>
{
    private readonly ISurveyService _service;
    public SurveyController(ISurveyService s) : base(s) { _service = s; }

    [HttpGet("bycategory/{categoryId}")]
    public async Task<ActionResult<List<SurveyDto>>> GetByCategory(int categoryId)
        => Ok(await _service.GetByCategoryAsync(categoryId));

    [HttpGet("byuser/{userId}")]
    public async Task<ActionResult<List<SurveyDto>>> GetByUser(int userId)
        => Ok(await _service.GetByUserAsync(userId));
}

[Route("api/[controller]")]
public class QuestionController : CrudController<QuestionDto, QuestionPostDto>
{
    private readonly IQuestionService _service;
    public QuestionController(IQuestionService s) : base(s) { _service = s; }

    [HttpGet("bysurvey/{surveyId}")]
    public async Task<ActionResult<List<QuestionDto>>> GetBySurvey(int surveyId)
        => Ok(await _service.GetBySurveyAsync(surveyId));
}

[Route("api/[controller]")]
public class OptionController : CrudController<OptionDto, OptionPostDto>
{
    private readonly IOptionService _service;
    public OptionController(IOptionService s) : base(s) { _service = s; }

    [HttpGet("byquestion/{questionId}")]
    public async Task<ActionResult<List<OptionDto>>> GetByQuestion(int questionId)
        => Ok(await _service.GetByQuestionAsync(questionId));
}

[Route("api/[controller]")]
public class SurveyAnswerController : CrudController<SurveyAnswerDto, SurveyAnswerPostDto>
{
    private readonly ISurveyAnswerService _service;
    public SurveyAnswerController(ISurveyAnswerService s) : base(s) { _service = s; }

    [HttpGet("bysurvey/{surveyId}")]
    public async Task<ActionResult<List<SurveyAnswerDto>>> GetBySurvey(int surveyId)
        => Ok(await _service.GetBySurveyAsync(surveyId));
}

[Route("api/[controller]")]
public class UserAnswerController : CrudController<UserAnswerDto, UserAnswerPostDto>
{
    private readonly IUserAnswerService _service;
    public UserAnswerController(IUserAnswerService s) : base(s) { _service = s; }

    [HttpGet("byuser/{userId}")]
    public async Task<ActionResult<List<UserAnswerDto>>> GetByUser(int userId)
        => Ok(await _service.GetByUserAsync(userId));
}