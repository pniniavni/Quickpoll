using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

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
