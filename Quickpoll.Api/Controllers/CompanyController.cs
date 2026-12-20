using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[Route("api/[controller]")]
public class CompanyController : CrudController<CompanyDto, CompanyPostDto>
{
    public CompanyController(ICompanyService s) : base(s) { }
}
