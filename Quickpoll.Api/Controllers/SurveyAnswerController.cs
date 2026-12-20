using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[Route("api/[controller]")]
public class SurveyAnswerController : CrudController<SurveyAnswerDto, SurveyAnswerPostDto>
{
    private readonly ISurveyAnswerService _service;
    public SurveyAnswerController(ISurveyAnswerService s) : base(s) { _service = s; }

    [HttpGet("bysurvey/{surveyId}")]
    public async Task<ActionResult<List<SurveyAnswerDto>>> GetBySurvey(int surveyId)
        => Ok(await _service.GetBySurveyAsync(surveyId));
}
