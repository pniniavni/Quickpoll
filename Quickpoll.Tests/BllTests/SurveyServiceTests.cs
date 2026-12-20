using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL;
using DAL.Repositories;
using Moq;

namespace Quickpoll.Tests.BllTests;

public class SurveyServiceTests
{
    private readonly Mock<ISurveyRepository> _repositoryMock;
    private readonly SurveyService _service;

    public SurveyServiceTests()
    {
        // A fake repository: we decide what it returns, so no database is needed.
        _repositoryMock = new Mock<ISurveyRepository>();

        // The real mapper, built from the project's MappingProfile.
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>())
            .CreateMapper();

        _service = new SurveyService(_repositoryMock.Object, mapper);
    }

    // ===== כאן את כותבת את הבדיקה הראשונה =====
    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        // Arrange: tell the fake repository to return null for id 999
        _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Survey?)null);

        // Act: ask the service for survey 999
        var result = await _service.GetByIdAsync(999);

        // Assert: we expect null
        Assert.Null(result);
    }
    [Fact]
    public async Task GetByCategoryAsync_ReturnsMappedSurveys()
    {
        // Arrange: the fake repository returns one survey that belongs to category 5
        var surveys = new List<Survey>
        {
            new Survey
            {
                Id = 1,
                Name = "Survey 1",
                CategoryId = 5,
                Category = new Category { Id = 5, Name = "Food" }
            }
        };
        _repositoryMock.Setup(r => r.GetByCategoryAsync(5)).ReturnsAsync(surveys);

        // Act
        var result = await _service.GetByCategoryAsync(5);

        // Assert: one survey came back, and the mapper copied the names correctly
        Assert.Single(result);
        Assert.Equal("Survey 1", result[0].Name);
        Assert.Equal("Food", result[0].CategoryName);
    }
}