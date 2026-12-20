using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Quickpoll.Api.Controllers;

namespace Quickpoll.Tests.ApiTests;

public class SurveyControllerTests
{
    private readonly Mock<ISurveyService> _serviceMock;
    private readonly SurveyController _controller;

    public SurveyControllerTests()
    {
        // A fake service: we decide what it returns
        _serviceMock = new Mock<ISurveyService>();
        _controller = new SurveyController(_serviceMock.Object);
    }

    // Your own test: a missing survey returns 404
    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((SurveyDto?)null);

        var result = await _controller.GetById(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithList()
    {
        var list = new List<SurveyDto> { new SurveyDto { Id = 1 }, new SurveyDto { Id = 2 } };
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(list);

        var result = await _controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<List<SurveyDto>>(ok.Value);
        Assert.Equal(2, returned.Count);
    }

    [Fact]
    public async Task Add_ValidSurvey_ReturnsOk()
    {
        var created = new SurveyDto { Id = 1, Name = "New survey" };
        _serviceMock.Setup(s => s.AddAsync(It.IsAny<SurveyPostDto>())).ReturnsAsync(created);

        var result = await _controller.Add(new SurveyPostDto { Name = "New survey" });

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_MissingId_ReturnsNotFound()
    {
        _serviceMock.Setup(s => s.DeleteAsync(999)).ReturnsAsync(false);

        var result = await _controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingId_ReturnsNoContent()
    {
        _serviceMock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetByCategory_ReturnsOkWithSurveys()
    {
        var list = new List<SurveyDto> { new SurveyDto { Id = 1, CategoryId = 5 } };
        _serviceMock.Setup(s => s.GetByCategoryAsync(5)).ReturnsAsync(list);

        var result = await _controller.GetByCategory(5);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<List<SurveyDto>>(ok.Value);
        Assert.Single(returned);
    }
}