using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[Route("api/[controller]")]
public class CouponController : CrudController<CouponDto, CouponPostDto>
{
    public CouponController(ICouponService s) : base(s) { }
}
