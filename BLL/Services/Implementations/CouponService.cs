using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class CouponService : Service<Coupon, CouponDto, CouponPostDto>, ICouponService { public CouponService(ICouponRepository r, IMapper m) : base(r, m) { }
    public Task<CouponDto> AddWithImageAsync(CouponPostDto dto, Stream image, string fileName)
        => throw new NotImplementedException();
}
