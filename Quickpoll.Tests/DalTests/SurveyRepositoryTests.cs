using DAL;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Quickpoll.Tests.DalTests;

public class SurveyRepositoryTests
{
    private readonly SurveyDbContext _context;
    private readonly SurveyRepository _repository;

    public SurveyRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<SurveyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new SurveyDbContext(options);
        _repository = new SurveyRepository(_context);
    }

    // Creates the rows a survey needs (company, user, coupon, category).
    // Returns a survey that is NOT saved yet.
    private Survey CreateSurvey(string name = "Test survey")
    {
        var company = new Company { Name = "Test company" };
        var user = new User { Mail = "a@test.com", Password = "123", Company = company };
        var coupon = new Coupon { Description = "desc", Image = "img.png", FileToDownload = "file.pdf" };
        var category = new Category { Name = "Test category" };

        _context.AddRange(company, user, coupon, category);
        _context.SaveChanges();

        return new Survey
        {
            Name = name,
            Date = DateTime.Today,
            UserId = user.Id,
            CouponId = coupon.Id,
            CategoryId = category.Id
        };
    }

    // ===== כאן את כותבת את הבדיקה הראשונה, לבד =====
    [Fact]
    public async Task AddAsync_SavesSurvey()
    {
        var survey = CreateSurvey();
        var result = await _repository.AddAsync(survey);
        Assert.True(result.Id > 0);
        Assert.Equal(1, await _context.Surveys.CountAsync());
    }
    [Fact]
    public async Task GetByIdAsync_ReturnsSurveyWithRelations()
    {
        var survey = CreateSurvey();
        await _repository.AddAsync(survey);

        var result = await _repository.GetByIdAsync(survey.Id);

        Assert.NotNull(result);
        Assert.NotNull(result.User);
        Assert.NotNull(result.Coupon);
        Assert.NotNull(result.Category);
    }

    [Fact]
    public async Task UpdateAsync_MissingId_ReturnsNull()
    {
        var missing = new Survey { Id = 999, Name = "Does not exist" };

        var result = await _repository.UpdateAsync(missing);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_ReturnsTrueAndRemovesSurvey()
    {
        var survey = CreateSurvey();
        await _repository.AddAsync(survey);

        var result = await _repository.DeleteAsync(survey.Id);

        Assert.True(result);
        Assert.Equal(0, await _context.Surveys.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_MissingId_ReturnsFalse()
    {
        var result = await _repository.DeleteAsync(999);

        Assert.False(result);
    }
}