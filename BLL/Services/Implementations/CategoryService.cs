using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class CategoryService : Service<Category, CategoryDto, CategoryPostDto>, ICategoryService { public CategoryService(ICategoryRepository r, IMapper m) : base(r, m) { } }
