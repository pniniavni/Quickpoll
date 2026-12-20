using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class CouponService : Service<Coupon, CouponDto, CouponPostDto>, ICouponService
{
    private readonly IImageService _imageService;

    public CouponService(ICouponRepository r, IMapper m, IImageService imageService) : base(r, m)
    {
        _imageService = imageService;
    }

    public async Task<CouponDto> AddWithImageAsync(CouponPostDto dto, Stream image, string fileName)
    {
        var savedFileName = await _imageService.SaveAsync(image, fileName);
        try
        {
            dto.Image = savedFileName;
            return await AddAsync(dto);
        }
        catch
        {
            _imageService.Delete(savedFileName);
            throw;
        }
    }
}