using AutoMapper;
using DAL;
using DTO;

namespace BLL.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Company, CompanyDto>();
        CreateMap<CompanyPostDto, Company>();
        CreateMap<Coupon, CouponDto>();
        CreateMap<CouponPostDto, Coupon>();
        CreateMap<Category, CategoryDto>();
        CreateMap<CategoryPostDto, Category>();
        CreateMap<User, UserDto>()
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.Company == null ? string.Empty : s.Company.Name));
        CreateMap<UserPostDto, User>();
        CreateMap<Survey, SurveyDto>()
            .ForMember(d => d.CouponDescription, o => o.MapFrom(s => s.Coupon == null ? string.Empty : s.Coupon.Description))
            .ForMember(d => d.UserMail, o => o.MapFrom(s => s.User == null ? string.Empty : s.User.Mail))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category == null ? string.Empty : s.Category.Name));
        CreateMap<SurveyPostDto, Survey>();
        CreateMap<Question, QuestionDto>();
        CreateMap<QuestionPostDto, Question>();
        CreateMap<Option, OptionDto>();
        CreateMap<OptionPostDto, Option>();
        CreateMap<SurveyAnswer, SurveyAnswerDto>();
        CreateMap<SurveyAnswerPostDto, SurveyAnswer>();
        CreateMap<UserAnswer, UserAnswerDto>();
        CreateMap<UserAnswerPostDto, UserAnswer>();
    }
}