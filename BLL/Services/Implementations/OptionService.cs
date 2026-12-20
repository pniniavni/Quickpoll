using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class OptionService : Service<Option, OptionDto, OptionPostDto>, IOptionService
{
    private readonly IOptionRepository OptionRepository;
    public OptionService(IOptionRepository r, IMapper m) : base(r, m) => OptionRepository = r;
    public async Task<List<OptionDto>> GetByQuestionAsync(int id) => Mapper.Map<List<OptionDto>>(await OptionRepository.GetByQuestionAsync(id));
}
