using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class CouponService : Service<Coupon, CouponDto, CouponPostDto>, ICouponService { public CouponService(ICouponRepository r, IMapper m) : base(r, m) { } }
