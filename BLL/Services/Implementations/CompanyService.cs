using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class CompanyService : Service<Company, CompanyDto, CompanyPostDto>, ICompanyService { public CompanyService(ICompanyRepository r, IMapper m) : base(r, m) { } }
