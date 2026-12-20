using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class SurveyService : Service<Survey, SurveyDto, SurveyPostDto>, ISurveyService
{
    private readonly ISurveyRepository SurveyRepository;
    public SurveyService(ISurveyRepository r, IMapper m) : base(r, m) => SurveyRepository = r;
    public async Task<List<SurveyDto>> GetByCategoryAsync(int id) => Mapper.Map<List<SurveyDto>>(await SurveyRepository.GetByCategoryAsync(id));
    public async Task<List<SurveyDto>> GetByUserAsync(int id) => Mapper.Map<List<SurveyDto>>(await SurveyRepository.GetByUserAsync(id));
}
