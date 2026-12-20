using DTO;

namespace BLL.Services;

public interface ICouponService : IService<CouponDto, CouponPostDto> {
    Task<CouponDto> AddWithImageAsync(CouponPostDto dto, Stream image, string fileName);
}
