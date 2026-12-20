using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class SurveyAnswerService : Service<SurveyAnswer, SurveyAnswerDto, SurveyAnswerPostDto>, ISurveyAnswerService
{
    private readonly ISurveyAnswerRepository AnswerRepository;
    public SurveyAnswerService(ISurveyAnswerRepository r, IMapper m) : base(r, m) => AnswerRepository = r;
    public async Task<List<SurveyAnswerDto>> GetBySurveyAsync(int id) => Mapper.Map<List<SurveyAnswerDto>>(await AnswerRepository.GetBySurveyAsync(id));
}
