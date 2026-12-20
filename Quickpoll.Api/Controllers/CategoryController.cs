using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[Route("api/[controller]")]
public class CategoryController : CrudController<CategoryDto, CategoryPostDto>
{
    public CategoryController(ICategoryService s) : base(s) { }
}
