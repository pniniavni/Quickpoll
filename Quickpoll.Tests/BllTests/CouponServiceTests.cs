using AutoMapper;
using BLL.Services;
using DAL;
using DAL.Repositories;
using DTO;
using Moq;

namespace Quickpoll.Tests.BllTests;

public class CouponServiceTests
{
    private readonly Mock<ICouponRepository> _repoMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IImageService> _imageMock = new();
    private readonly CouponService _service;

    public CouponServiceTests()
    {
        _service = new CouponService(_repoMock.Object, _mapperMock.Object, _imageMock.Object);
    }

    [Fact]
    public async Task AddWithImageAsync_WhenAddFails_DeletesSavedImage()
    {
        // Arrange: the image saves fine, but the repository throws
        _imageMock.Setup(i => i.SaveAsync(It.IsAny<Stream>(), "pic.jpg"))
                  .ReturnsAsync("saved.jpg");
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Coupon>()))
                 .ThrowsAsync(new InvalidOperationException());

        // Act + Assert: the exception goes up
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.AddWithImageAsync(new CouponPostDto(), new MemoryStream(), "pic.jpg"));

        // Assert: the saved image was deleted (no orphan images)
        _imageMock.Verify(i => i.Delete("saved.jpg"), Times.Once);
    }
    [Fact]
    public async Task AddWithImageAsync_WhenAddSucceeds_DoesNotDeleteSavedImage()
    {
        // Arrange: הכנה
        var coupon = new Coupon { Description = "d", Image = "saved.jpg", FileToDownload = "f" };
        var couponDto = new CouponDto { Id = 1, Image = "saved.jpg" };

        _imageMock.Setup(i => i.SaveAsync(It.IsAny<Stream>(), "pic.jpg"))
                  .ReturnsAsync("saved.jpg");
        _mapperMock.Setup(m => m.Map<Coupon>(It.IsAny<CouponPostDto>())).Returns(coupon);
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Coupon>())).ReturnsAsync(coupon);
        _mapperMock.Setup(m => m.Map<CouponDto>(It.IsAny<Coupon>())).Returns(couponDto);

        // Act: הפעלה
        var result = await _service.AddWithImageAsync(new CouponPostDto(), new MemoryStream(), "pic.jpg");

        // Assert: בדיקה
        Assert.NotNull(result);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Coupon>()), Times.Once);
        _imageMock.Verify(i => i.Delete(It.IsAny<string>()), Times.Never);
    }
}