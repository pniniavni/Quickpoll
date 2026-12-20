using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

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
