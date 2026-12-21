using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Quickpoll.Api.Controllers;

namespace Quickpoll.Tests.ApiTests;

public class CouponControllerTests
{
    private readonly Mock<ICouponService> _serviceMock = new();
    private readonly CouponController _controller;

    public CouponControllerTests()
    {
        _controller = new CouponController(_serviceMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.Request.Scheme = "http";
        _controller.Request.Host = new HostString("localhost:5286");
    }

    [Fact]
    public async Task GetByIdWithImage_WhenMissing_ReturnsNotFound()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((CouponDto?)null);

        // Act
        var result = await _controller.GetByIdWithImage(99);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetByIdWithImage_WhenExists_ReturnsFullImageUrl()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(new CouponDto
        {
            Id = 1,
            Description = "d",
            FileToDownload = "f",
            Image = "abc.jpg"
        });

        // Act
        var result = await _controller.GetByIdWithImage(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<CouponDto>(ok.Value);
        Assert.Equal("http://localhost:5286/images/abc.jpg", dto.Image);
    }
    [Fact]
    public async Task AddWithImage_WhenImageIsMissing_ReturnsBadRequest()
    {
        // Arrange
        var description = "Test coupon";
        var fileToDownload = "test.pdf";
        IFormFile? image = null;
        // Act
        var result = await _controller.AddWithImage(description, fileToDownload, image!);
        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Image file is required.", badRequestResult.Value);
    }
}