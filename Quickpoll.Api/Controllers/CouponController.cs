using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Quickpoll.Api.Controllers;

[Route("api/[controller]")]
public class CouponController : CrudController<CouponDto, CouponPostDto>
{
    private readonly ICouponService _couponService;

    public CouponController(ICouponService s) : base(s)
    {
        _couponService = s;
    }

    [HttpPost("with-image")]
    public async Task<ActionResult<CouponDto>> AddWithImage(
        [FromForm] string description,
        [FromForm] string? fileToDownload,
        IFormFile image)
    {
        if (image is null || image.Length == 0)
            return BadRequest("Image file is required.");

        var dto = new CouponPostDto
        {
            Description = description,
            FileToDownload = fileToDownload ?? string.Empty
        };

        try
        {
            await using var stream = image.OpenReadStream();
            var result = await _couponService.AddWithImageAsync(dto, stream, image.FileName);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet("{id}/with-image")]
    public async Task<ActionResult<CouponDto>> GetByIdWithImage(int id)
    {
        var coupon = await _couponService.GetByIdAsync(id);
        if (coupon is null)
            return NotFound();

        return Ok(new CouponDto
        {
            Id = coupon.Id,
            Description = coupon.Description,
            FileToDownload = coupon.FileToDownload,
            Image = string.IsNullOrEmpty(coupon.Image)
                ? string.Empty
                : $"{Request.Scheme}://{Request.Host}/images/{coupon.Image}"
        });
    }
}