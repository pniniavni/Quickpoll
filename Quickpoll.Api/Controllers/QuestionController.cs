using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[Route("api/[controller]")]
public class QuestionController : CrudController<QuestionDto, QuestionPostDto>
{
    private readonly IQuestionService _service;
    public QuestionController(IQuestionService s) : base(s) { _service = s; }

    [HttpGet("bysurvey/{surveyId}")]
    public async Task<ActionResult<List<QuestionDto>>> GetBySurvey(int surveyId)
        => Ok(await _service.GetBySurveyAsync(surveyId));
}
