using AutoMapper;
using DAL;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class QuestionService : Service<Question, QuestionDto, QuestionPostDto>, IQuestionService
{
    private readonly IQuestionRepository QuestionRepository;
    public QuestionService(IQuestionRepository r, IMapper m) : base(r, m) => QuestionRepository = r;
    public async Task<List<QuestionDto>> GetBySurveyAsync(int id) => Mapper.Map<List<QuestionDto>>(await QuestionRepository.GetBySurveyAsync(id));
}
