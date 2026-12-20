using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[Route("api/[controller]")]
public class OptionController : CrudController<OptionDto, OptionPostDto>
{
    private readonly IOptionService _service;
    public OptionController(IOptionService s) : base(s) { _service = s; }

    [HttpGet("byquestion/{questionId}")]
    public async Task<ActionResult<List<OptionDto>>> GetByQuestion(int questionId)
        => Ok(await _service.GetByQuestionAsync(questionId));
}
