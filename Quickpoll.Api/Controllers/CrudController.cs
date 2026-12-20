using BLL.Services;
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
