using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[Route("api/[controller]")]
public class UserAnswerController : CrudController<UserAnswerDto, UserAnswerPostDto>
{
    private readonly IUserAnswerService _service;
    public UserAnswerController(IUserAnswerService s) : base(s) { _service = s; }

    [HttpGet("byuser/{userId}")]
    public async Task<ActionResult<List<UserAnswerDto>>> GetByUser(int userId)
        => Ok(await _service.GetByUserAsync(userId));
}
